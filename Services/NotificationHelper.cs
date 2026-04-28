using System;
using System.Threading.Tasks;
using Plugin.LocalNotification;
using Zikr2.Models;
using Microsoft.Maui.Devices;
using Microsoft.Maui.ApplicationModel;

namespace Zikr2.Services
{
    public static class NotificationHelper
    {
        private static int _notificationId = 0;
        private static bool _isInitialized = false;

        public static async Task Initialize()
        {
            try
            {
                await LocalNotificationCenter.Current.RequestNotificationPermission();

                if (DeviceInfo.Platform == DevicePlatform.Android && DeviceInfo.Version.Major >= 33)
                {
                    await Permissions.RequestAsync<Permissions.PostNotifications>();
                }

                _isInitialized = true;
                System.Diagnostics.Debug.WriteLine("✅ Уведомления инициализированы");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Ошибка инициализации: {ex.Message}");
            }
        }

        public static async Task SendNormalNotification(string title, string description)
        {
            try
            {
                if (!_isInitialized) await Initialize();

                var notification = new Plugin.LocalNotification.NotificationRequest
                {
                    NotificationId = GetNextNotificationId(),
                    Title = title,
                    Description = description,
                    BadgeNumber = 1
                };

                await LocalNotificationCenter.Current.Show(notification);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Ошибка: {ex.Message}");
            }
        }

        public static async Task SendUrgentNotification(string title, string description)
        {
            try
            {
                if (!_isInitialized) await Initialize();

                try
                {
                    if (Vibration.Default.IsSupported)
                        Vibration.Default.Vibrate(1000);
                }
                catch { }

                var notification = new Plugin.LocalNotification.NotificationRequest
                {
                    NotificationId = GetNextNotificationId(),
                    Title = title,
                    Description = description,
                    BadgeNumber = 1
                };

                await LocalNotificationCenter.Current.Show(notification);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Ошибка: {ex.Message}");
            }
        }

        public static async Task SendNewRequestNotification(string description, PriorityLevel priority, string equipmentName)
        {
            string shortDesc = description.Length > 50 ? description.Substring(0, 47) + "..." : description;

            if (priority == PriorityLevel.Высокий)
            {
                await SendUrgentNotification($"🔴 СРОЧНО! {equipmentName}", $"⚠️ {shortDesc}");
            }
            else
            {
                string icon = priority == PriorityLevel.Средний ? "🟡" : "🟢";
                await SendNormalNotification($"{icon} Новая заявка: {equipmentName}", shortDesc);
            }
        }

        public static async Task SendRequestAssignedNotification(string equipmentName, string assignedTo)
        {
            await SendNormalNotification("🔧 Заявка назначена", $"Заявка на {equipmentName} назначена {assignedTo}");
        }

        public static async Task SendRequestCompletedNotification(string equipmentName, string masterName)
        {
            await SendNormalNotification("✅ Заявка выполнена", $"Заявка на {equipmentName} выполнена {masterName}");
        }

        public static async Task SendNewMessageNotification(string fromUser, string subject)
        {
            await SendNormalNotification("💬 Новое сообщение", $"От: {fromUser}\n{subject}");
        }

        public static async Task SendNewTicketNotification(string fromUser, string subject)
        {
            await SendNormalNotification("❓ Новое обращение", $"От: {fromUser}\n{subject}");
        }

        private static int GetNextNotificationId()
        {
            _notificationId++;
            if (_notificationId > 9999) _notificationId = 1;
            return _notificationId;
        }
    }
}