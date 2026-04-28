using System;

namespace Zikr2.Models
{
    public class AppSettings
    {
        public bool IsDarkTheme { get; set; }
        public bool NotificationsEnabled { get; set; } = true;
        public bool AutoBackup { get; set; }
        public int AutoBackupIntervalDays { get; set; } = 7;
        public string LastBackupDate { get; set; } = string.Empty;
        public bool LoggingEnabled { get; set; } = true;
        public int LogRetentionDays { get; set; } = 30;
        public bool SoundEnabled { get; set; } = true;
        public string Language { get; set; } = "ru";
    }
}