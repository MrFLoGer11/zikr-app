using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Zikr2.Models;

namespace Zikr2.Services
{
    public static class SettingsService
    {
        private static readonly string _settingsFilePath = Path.Combine(FileSystem.AppDataDirectory, "settings.json");
        private static AppSettings _currentSettings = new AppSettings();
        private static bool _isLoaded = false;

        public static async Task<AppSettings> GetSettings()
        {
            await EnsureLoaded();
            return _currentSettings;
        }

        private static async Task EnsureLoaded()
        {
            if (!_isLoaded)
            {
                await LoadSettings();
                _isLoaded = true;
            }
        }

        public static async Task LoadSettings()
        {
            try
            {
                if (File.Exists(_settingsFilePath))
                {
                    string json = await File.ReadAllTextAsync(_settingsFilePath);
                    _currentSettings = JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки настроек: {ex.Message}");
            }
        }

        public static async Task SaveSettings(AppSettings settings)
        {
            try
            {
                _currentSettings = settings;
                string json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
                await File.WriteAllTextAsync(_settingsFilePath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка сохранения настроек: {ex.Message}");
            }
        }

        public static async Task<bool> IsDarkTheme()
        {
            await EnsureLoaded();
            return _currentSettings.IsDarkTheme;
        }

        public static async Task ToggleTheme()
        {
            await EnsureLoaded();
            _currentSettings.IsDarkTheme = !_currentSettings.IsDarkTheme;
            await SaveSettings(_currentSettings);
        }

        public static Color GetBackgroundColor()
        {
            return _currentSettings.IsDarkTheme ? Color.FromArgb("#1E1E1E") : Color.FromArgb("#F5F5F5");
        }

        public static Color GetTextColor()
        {
            return _currentSettings.IsDarkTheme ? Colors.White : Color.FromArgb("#2C3E50");
        }

        public static Color GetCardColor()
        {
            return _currentSettings.IsDarkTheme ? Color.FromArgb("#2D2D2D") : Colors.White;
        }
    }
}