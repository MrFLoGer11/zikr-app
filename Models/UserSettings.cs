using System;

namespace Zikr2.Models
{
    public class UserSettings
    {
        public string Login { get; set; } = string.Empty;
        public bool IsDarkTheme { get; set; }
        public string Language { get; set; } = "ru";
        public bool NotificationsEnabled { get; set; } = true;
        public bool SoundEnabled { get; set; } = true;
    }
}