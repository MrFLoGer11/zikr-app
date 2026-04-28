using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Zikr2.Models;

namespace Zikr2.Services
{
    public static class ReportService
    {
        public static async Task<string> GenerateReport(List<WorkRequest> requests, string reportType)
        {
            try
            {
                string content = GenerateTextContent(requests, reportType);
                string fileName = $"Report_{reportType}_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
                string filePath = Path.Combine(FileSystem.CacheDirectory, fileName);

                await File.WriteAllTextAsync(filePath, content, Encoding.UTF8);
                return filePath;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка создания отчета: {ex.Message}");
                return string.Empty;
            }
        }

        private static string GenerateTextContent(List<WorkRequest> requests, string reportType)
        {
            var sb = new StringBuilder();

            sb.AppendLine("==========================================");
            sb.AppendLine("     ПОТОК ИСПРАВЛЕНИЙ - Служба КИПиА");
            sb.AppendLine("              ООО \"ЭФКО\"");
            sb.AppendLine("==========================================");
            sb.AppendLine();
            sb.AppendLine($"ОТЧЕТ: {reportType}");
            sb.AppendLine($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}");
            sb.AppendLine($"Количество заявок: {requests.Count}");
            sb.AppendLine();
            sb.AppendLine("==========================================");
            sb.AppendLine();

            sb.AppendLine("--------------------------------------------------------------------------------------------------------");
            sb.AppendLine("| №  | Оборудование            | Описание                 | Место           | Статус     | Дата       |");
            sb.AppendLine("--------------------------------------------------------------------------------------------------------");

            int counter = 1;
            foreach (var r in requests)
            {
                string status = GetStatusText(r.Status);
                string date = r.CreatedDate.ToString("dd.MM.yyyy HH:mm");

                sb.AppendLine($"| {counter,-3}| {r.EquipmentName,-24}| {r.ProblemDescription,-24}| {r.Location,-15}| {status,-10}| {date,-10}|");
                counter++;
            }

            sb.AppendLine("--------------------------------------------------------------------------------------------------------");
            sb.AppendLine();

            sb.AppendLine("==========================================");
            sb.AppendLine("ИТОГОВАЯ СТАТИСТИКА:");
            sb.AppendLine("==========================================");
            sb.AppendLine($"Всего заявок: {requests.Count}");
            sb.AppendLine($"Выполнено: {requests.Count(r => r.Status == RequestStatus.Готово)}");
            sb.AppendLine($"В работе: {requests.Count(r => r.Status == RequestStatus.ВРаботе)}");
            sb.AppendLine($"Ожидает: {requests.Count(r => r.Status == RequestStatus.Ожидание)}");
            sb.AppendLine($"Отменено: {requests.Count(r => r.Status == RequestStatus.Отменено)}");
            sb.AppendLine();
            sb.AppendLine($"Высоких: {requests.Count(r => r.Priority == PriorityLevel.Высокий)}");
            sb.AppendLine($"Средних: {requests.Count(r => r.Priority == PriorityLevel.Средний)}");
            sb.AppendLine($"Низких: {requests.Count(r => r.Priority == PriorityLevel.Низкий)}");
            sb.AppendLine();

            sb.AppendLine("==========================================");
            sb.AppendLine("Отчет сформирован автоматически");
            sb.AppendLine("Система управления заявками \"Поток исправлений\"");
            sb.AppendLine("По всем вопросам: служба КИПиА");
            sb.AppendLine("==========================================");

            return sb.ToString();
        }

        private static string GetStatusText(RequestStatus status)
        {
            return status switch
            {
                RequestStatus.Ожидание => "Ожидает",
                RequestStatus.ВРаботе => "В работе",
                RequestStatus.Готово => "Выполнено",
                RequestStatus.Отменено => "Отменено",
                _ => "Неизвестно"
            };
        }

        public static async Task ShareReport(string filePath, Page currentPage)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    await currentPage.DisplayAlert("Ошибка", "Файл не найден", "OK");
                    return;
                }

                await Share.Default.RequestAsync(new ShareFileRequest
                {
                    Title = "Отправка отчета",
                    File = new ShareFile(filePath, "text/plain")
                });
            }
            catch (Exception ex)
            {
                await currentPage.DisplayAlert("Ошибка отправки",
                    "Не удалось отправить файл. Файл сохранен в папке приложения.", "OK");

                await currentPage.DisplayAlert("Файл сохранен",
                    $"Отчет доступен по пути:\n{filePath}", "OK");
            }
        }

        public static async Task<string> GenerateDetailedReport(List<WorkRequest> requests, string reportType,
            DateTime startDate, DateTime endDate, string masterName = "")
        {
            try
            {
                var filteredRequests = requests
                    .Where(r => r.CreatedDate.Date >= startDate.Date && r.CreatedDate.Date <= endDate.Date)
                    .ToList();

                if (!string.IsNullOrEmpty(masterName) && masterName != "Все мастера")
                {
                    filteredRequests = filteredRequests.Where(r => r.AssignedTo == masterName).ToList();
                }

                return await GenerateReport(filteredRequests, $"{reportType} {startDate:dd.MM.yyyy}-{endDate:dd.MM.yyyy}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка создания детального отчета: {ex.Message}");
                return string.Empty;
            }
        }
    }
}