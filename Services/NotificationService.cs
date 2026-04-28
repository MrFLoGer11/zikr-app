using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using  Zikr2.Models;

namespace Zikr2.Services
{
    public static class NotificationService
    {
        public static async void SendHighPriorityAlert(Page currentPage, string title, string message)
        {
            try
            {
                // Визуальное уведомление
                await currentPage.DisplayAlert(title, message, "OK");

                // TODO: Для реального звука на Android нужно добавить MediaPlayer
                // Пока просто вибрация (если доступна)
                try
                {
                    // Имитация звука (в реальном приложении нужно добавить библиотеку)
                    System.Diagnostics.Debug.WriteLine("🔔 ЗВУКОВОЕ ОПОВЕЩЕНИЕ!");
                }
                catch { }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка уведомления: {ex.Message}");
            }
        }

        public static async void CheckForHighPriority(Page currentPage)
        {
            try
            {
                var requests = await DataService.GetPendingRequests();
                int highPriorityCount = requests.Count(r => r.Priority == PriorityLevel.Высокий);
                if (highPriorityCount > 0)
                {
                    SendHighPriorityAlert(currentPage,
                        "⚠️ ВЫСОКИЙ ПРИОРИТЕТ!",
                        $"Поступила заявка ВЫСОКОГО приоритета!\nТребуется срочное выполнение!");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка проверки: {ex.Message}");
            }
        }
    }
}