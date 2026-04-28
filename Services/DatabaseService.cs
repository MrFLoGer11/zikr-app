using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Zikr2.Models;

namespace Zikr2.Services
{
    public static class DatabaseService
    {
        private static readonly string _requestsFilePath = Path.Combine(FileSystem.AppDataDirectory, "requests.json");
        private static readonly string _usersFilePath = Path.Combine(FileSystem.AppDataDirectory, "users.json");
        private static readonly string _messagesFilePath = Path.Combine(FileSystem.AppDataDirectory, "messages.json");
        private static readonly string _ticketsFilePath = Path.Combine(FileSystem.AppDataDirectory, "tickets.json");

        public static async Task SaveRequestsAsync(List<WorkRequest> requests)
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(requests, options);
                await File.WriteAllTextAsync(_requestsFilePath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка сохранения заявок: {ex.Message}");
            }
        }

        public static async Task<List<WorkRequest>> LoadRequestsAsync()
        {
            try
            {
                if (File.Exists(_requestsFilePath))
                {
                    string json = await File.ReadAllTextAsync(_requestsFilePath);
                    return JsonSerializer.Deserialize<List<WorkRequest>>(json) ?? new List<WorkRequest>();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки заявок: {ex.Message}");
            }
            return new List<WorkRequest>();
        }

        public static async Task SaveUsersAsync(List<User> users)
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(users, options);
                await File.WriteAllTextAsync(_usersFilePath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка сохранения пользователей: {ex.Message}");
            }
        }

        public static async Task<List<User>> LoadUsersAsync()
        {
            try
            {
                if (File.Exists(_usersFilePath))
                {
                    string json = await File.ReadAllTextAsync(_usersFilePath);
                    return JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки пользователей: {ex.Message}");
            }
            return new List<User>();
        }

        public static async Task SaveMessagesAsync(List<Message> messages)
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(messages, options);
                await File.WriteAllTextAsync(_messagesFilePath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка сохранения сообщений: {ex.Message}");
            }
        }

        public static async Task<List<Message>> LoadMessagesAsync()
        {
            try
            {
                if (File.Exists(_messagesFilePath))
                {
                    string json = await File.ReadAllTextAsync(_messagesFilePath);
                    return JsonSerializer.Deserialize<List<Message>>(json) ?? new List<Message>();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки сообщений: {ex.Message}");
            }
            return new List<Message>();
        }

        public static async Task SaveTicketsAsync(List<Ticket> tickets)
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(tickets, options);
                await File.WriteAllTextAsync(_ticketsFilePath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка сохранения обращений: {ex.Message}");
            }
        }

        public static async Task<List<Ticket>> LoadTicketsAsync()
        {
            try
            {
                if (File.Exists(_ticketsFilePath))
                {
                    string json = await File.ReadAllTextAsync(_ticketsFilePath);
                    return JsonSerializer.Deserialize<List<Ticket>>(json) ?? new List<Ticket>();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки обращений: {ex.Message}");
            }
            return new List<Ticket>();
        }
    }
}