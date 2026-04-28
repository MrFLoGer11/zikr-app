using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using  Zikr2.Models;

namespace Zikr2.Services
{
    public static class UserSettingsService
    {
        private static readonly string _settingsFolder = Path.Combine(FileSystem.AppDataDirectory, "UserSettings");
        private static Dictionary<string, UserSettings> _settingsCache = new Dictionary<string, UserSettings>();

        static UserSettingsService()
        {
            if (!Directory.Exists(_settingsFolder))
                Directory.CreateDirectory(_settingsFolder);
        }

        private static string GetUserFilePath(string login)
        {
            return Path.Combine(_settingsFolder, $"{login}.json");
        }

        public static async Task<UserSettings> GetUserSettings(string login)
        {
            try
            {
                if (_settingsCache.ContainsKey(login))
                    return _settingsCache[login];

                string filePath = GetUserFilePath(login);
                if (File.Exists(filePath))
                {
                    string json = await File.ReadAllTextAsync(filePath);
                    var settings = JsonSerializer.Deserialize<UserSettings>(json) ?? new UserSettings { Login = login };
                    _settingsCache[login] = settings;
                    return settings;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки настроек: {ex.Message}");
            }

            // Настройки по умолчанию
            return new UserSettings { Login = login, IsDarkTheme = false, Language = "ru" };
        }

        public static async Task SaveUserSettings(UserSettings settings)
        {
            try
            {
                string filePath = GetUserFilePath(settings.Login);
                string json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
                await File.WriteAllTextAsync(filePath, json);
                _settingsCache[settings.Login] = settings;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка сохранения настроек: {ex.Message}");
            }
        }

        public static async Task<bool> IsDarkTheme(string login)
        {
            var settings = await GetUserSettings(login);
            return settings.IsDarkTheme;
        }

        public static async Task<string> GetLanguage(string login)
        {
            var settings = await GetUserSettings(login);
            return settings.Language;
        }

        public static async Task ToggleTheme(string login)
        {
            var settings = await GetUserSettings(login);
            settings.IsDarkTheme = !settings.IsDarkTheme;
            await SaveUserSettings(settings);
        }

        public static async Task SetLanguage(string login, string language)
        {
            var settings = await GetUserSettings(login);
            settings.Language = language;
            await SaveUserSettings(settings);
        }

        public static Color GetBackgroundColor(string login)
        {
            var settings = _settingsCache.ContainsKey(login) ? _settingsCache[login] : new UserSettings();
            return settings.IsDarkTheme ? Color.FromArgb("#1E1E1E") : Color.FromArgb("#F5F5F5");
        }

        public static Color GetTextColor(string login)
        {
            var settings = _settingsCache.ContainsKey(login) ? _settingsCache[login] : new UserSettings();
            return settings.IsDarkTheme ? Colors.White : Color.FromArgb("#2C3E50");
        }

        public static Color GetCardColor(string login)
        {
            var settings = _settingsCache.ContainsKey(login) ? _settingsCache[login] : new UserSettings();
            return settings.IsDarkTheme ? Color.FromArgb("#2D2D2D") : Colors.White;
        }
    }
}