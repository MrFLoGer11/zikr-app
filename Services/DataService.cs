using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Zikr2.Models;

namespace Zikr2.Services
{
    public static class DataService
    {
        private static List<WorkRequest> _requests = new List<WorkRequest>();
        private static List<WorkRequest> _deletedRequests = new List<WorkRequest>();
        private static int _nextId = 1;
        private static bool _isLoaded = false;

        private static async Task EnsureLoaded()
        {
            if (!_isLoaded)
            {
                _requests = await DatabaseService.LoadRequestsAsync();
                await LoadDeletedRequests();

                if (_requests.Count == 0)
                {
                    CreateTestData();
                }
                else
                {
                    _nextId = _requests.Max(r => r.Id) + 1;
                }
                _isLoaded = true;
            }
        }

        private static void CreateTestData()
        {
            _requests = new List<WorkRequest>();
            _nextId = 1;

            _requests.Add(new WorkRequest
            {
                Id = _nextId++,
                EquipmentName = "Датчик давления",
                EquipmentNumber = "ДД-001",
                ProblemDescription = "Нестабильные показания на дисплее",
                Location = "Цех-1, Линия розлива",
                Workshop = "Цех-1",
                Priority = PriorityLevel.Высокий,
                Status = RequestStatus.Ожидание,
                CreatedBy = "petrov",
                CreatedDate = DateTime.Now.AddHours(-2)
            });

            _requests.Add(new WorkRequest
            {
                Id = _nextId++,
                EquipmentName = "Расходомер",
                EquipmentNumber = "Р-156",
                ProblemDescription = "Нет сигнала на контроллер",
                Location = "Цех-2, Участок упаковки",
                Workshop = "Цех-2",
                Priority = PriorityLevel.Средний,
                Status = RequestStatus.ВРаботе,
                CreatedBy = "petrov",
                AssignedTo = "master",
                StartDate = DateTime.Now.AddHours(-1),
                CreatedDate = DateTime.Now.AddHours(-3)
            });

            _requests.Add(new WorkRequest
            {
                Id = _nextId++,
                EquipmentName = "Термопреобразователь",
                EquipmentNumber = "Т-089",
                ProblemDescription = "Завышенные показания температуры",
                Location = "Цех-3, Сушильная камера",
                Workshop = "Цех-3",
                Priority = PriorityLevel.Низкий,
                Status = RequestStatus.Готово,
                CreatedBy = "ivanov",
                AssignedTo = "master",
                StartDate = DateTime.Now.AddDays(-1),
                CompletionDate = DateTime.Now.AddHours(-12),
                Solution = "Выполнена калибровка датчика",
                CreatedDate = DateTime.Now.AddDays(-2)
            });

            _requests.Add(new WorkRequest
            {
                Id = _nextId++,
                EquipmentName = "Манометр",
                EquipmentNumber = "М-045",
                ProblemDescription = "Механическое повреждение корпуса",
                Location = "Цех-4, Компрессорная",
                Workshop = "Цех-4",
                Priority = PriorityLevel.Высокий,
                Status = RequestStatus.Ожидание,
                CreatedBy = "sidorov",
                CreatedDate = DateTime.Now.AddHours(-5)
            });

            _requests.Add(new WorkRequest
            {
                Id = _nextId++,
                EquipmentName = "Регулятор температуры",
                EquipmentNumber = "РТ-234",
                ProblemDescription = "Не держит заданную температуру",
                Location = "Цех-1, Термокамера",
                Workshop = "Цех-1",
                Priority = PriorityLevel.Средний,
                Status = RequestStatus.ВРаботе,
                CreatedBy = "petrov",
                AssignedTo = "master",
                StartDate = DateTime.Now.AddHours(-4),
                CreatedDate = DateTime.Now.AddHours(-6)
            });
        }

        public static async Task<List<WorkRequest>> GetAllRequests()
        {
            await EnsureLoaded();
            return _requests.OrderByDescending(r => r.CreatedDate).ToList();
        }

        public static async Task<List<WorkRequest>> GetRequestsByUser(string userName)
        {
            await EnsureLoaded();
            return _requests.Where(r => r.CreatedBy == userName).OrderByDescending(r => r.CreatedDate).ToList();
        }

        public static async Task<List<WorkRequest>> GetAssignedRequests(string masterName)
        {
            await EnsureLoaded();
            return _requests.Where(r => r.AssignedTo == masterName && r.Status != RequestStatus.Готово)
                           .OrderByDescending(r => r.CreatedDate).ToList();
        }

        public static async Task<List<WorkRequest>> GetPendingRequests()
        {
            await EnsureLoaded();
            return _requests.Where(r => r.Status == RequestStatus.Ожидание).OrderByDescending(r => r.CreatedDate).ToList();
        }

        public static async Task<List<WorkRequest>> GetCompletedRequests()
        {
            await EnsureLoaded();
            return _requests.Where(r => r.Status == RequestStatus.Готово).OrderByDescending(r => r.CompletionDate).ToList();
        }

        public static async Task<int> GetPendingRequestCount()
        {
            await EnsureLoaded();
            return _requests.Count(r => r.Status == RequestStatus.Ожидание);
        }

        public static async Task CreateRequest(WorkRequest request)
        {
            await EnsureLoaded();
            request.Id = _nextId++;
            request.Status = RequestStatus.Ожидание;
            request.CreatedDate = DateTime.Now;
            _requests.Add(request);
            await DatabaseService.SaveRequestsAsync(_requests);

            // ОТПРАВКА УВЕДОМЛЕНИЙ В ЗАВИСИМОСТИ ОТ ПРИОРИТЕТА
            var masters = await UserService.GetUsersByRole(UserRole.Мастер);

            foreach (var master in masters)
            {
                // Отправляем push-уведомление (звук/вибрация зависит от приоритета внутри метода)
                await NotificationHelper.SendNewRequestNotification(
                    request.ProblemDescription,
                    request.Priority,
                    request.EquipmentName
                );

                var message = new Message
                {
                    FromUser = request.CreatedBy,
                    ToUser = master.Login,
                    Subject = $"Новая заявка: {request.EquipmentName}",
                    Content = $"Приоритет: {request.Priority}\nПроблема: {request.ProblemDescription}\nМесто: {request.Location}",
                    IsUrgent = (request.Priority == PriorityLevel.Высокий),
                    SentDate = DateTime.Now,
                    IsRead = false
                };
                await MessageService.SendMessage(message);
            }

            // Для высокого приоритета отправляем дополнительное уведомление администраторам
            if (request.Priority == PriorityLevel.Высокий)
            {
                var admins = await UserService.GetUsersByRole(UserRole.Администратор);
                foreach (var admin in admins)
                {
                    await NotificationHelper.SendNewRequestNotification(
                        request.ProblemDescription,
                        request.Priority,
                        request.EquipmentName
                    );
                }
            }
        }

        public static async Task UpdateRequestStatus(int id, RequestStatus status, string? assignedTo = null)
        {
            await EnsureLoaded();
            var request = _requests.FirstOrDefault(r => r.Id == id);
            if (request != null)
            {
                request.Status = status;
                if (status == RequestStatus.ВРаботе && assignedTo != null)
                {
                    request.AssignedTo = assignedTo;
                    request.StartDate = DateTime.Now;
                    await NotificationHelper.SendRequestAssignedNotification(request.EquipmentName, assignedTo);
                }
                else if (status == RequestStatus.Готово)
                {
                    request.CompletionDate = DateTime.Now;
                    await NotificationHelper.SendRequestCompletedNotification(request.EquipmentName, request.AssignedTo ?? "Мастер");
                }
                await DatabaseService.SaveRequestsAsync(_requests);
            }
        }

        public static async Task UpdateRequest(WorkRequest request)
        {
            await EnsureLoaded();
            var existingRequest = _requests.FirstOrDefault(r => r.Id == request.Id);
            if (existingRequest != null)
            {
                var index = _requests.IndexOf(existingRequest);
                _requests[index] = request;
                await DatabaseService.SaveRequestsAsync(_requests);
            }
        }

        public static async Task<WorkRequest?> GetRequestById(int id)
        {
            await EnsureLoaded();
            return _requests.FirstOrDefault(r => r.Id == id);
        }

        public static async Task MoveToDeleted(int id)
        {
            await EnsureLoaded();
            var request = _requests.FirstOrDefault(r => r.Id == id);
            if (request != null)
            {
                request.Status = RequestStatus.Отменено;
                request.CompletionDate = DateTime.Now;
                _deletedRequests.Add(request);
                _requests.Remove(request);
                await DatabaseService.SaveRequestsAsync(_requests);
                await SaveDeletedRequests();
            }
        }

        public static async Task RestoreRequest(int id)
        {
            await EnsureLoaded();
            var request = _deletedRequests.FirstOrDefault(r => r.Id == id);
            if (request != null)
            {
                request.Status = RequestStatus.Ожидание;
                request.CompletionDate = null;
                _deletedRequests.Remove(request);
                _requests.Add(request);
                await DatabaseService.SaveRequestsAsync(_requests);
                await SaveDeletedRequests();
            }
        }

        public static async Task<List<WorkRequest>> GetDeletedRequests()
        {
            await EnsureLoaded();
            return _deletedRequests.OrderByDescending(r => r.CompletionDate).ToList();
        }

        private static async Task SaveDeletedRequests()
        {
            try
            {
                string filePath = Path.Combine(FileSystem.AppDataDirectory, "deleted_requests.json");
                string json = JsonSerializer.Serialize(_deletedRequests, new JsonSerializerOptions { WriteIndented = true });
                await File.WriteAllTextAsync(filePath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка сохранения удаленных: {ex.Message}");
            }
        }

        private static async Task LoadDeletedRequests()
        {
            try
            {
                string filePath = Path.Combine(FileSystem.AppDataDirectory, "deleted_requests.json");
                if (File.Exists(filePath))
                {
                    string json = await File.ReadAllTextAsync(filePath);
                    _deletedRequests = JsonSerializer.Deserialize<List<WorkRequest>>(json) ?? new List<WorkRequest>();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки удаленных: {ex.Message}");
            }
        }

        public static async Task PermanentDeleteRequest(int id)
        {
            await EnsureLoaded();
            var request = _deletedRequests.FirstOrDefault(r => r.Id == id);
            if (request != null)
            {
                _deletedRequests.Remove(request);
                await SaveDeletedRequests();
            }
        }
    }
}