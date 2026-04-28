using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using System;
using System.Threading.Tasks;
using Zikr2.Pages;
using Zikr2.Services;
using Zikr2.Models;

namespace Zikr2.Pages
{
    public abstract class BasePage : ContentPage
    {
        protected string UserLogin { get; private set; }
        protected UserRole UserRole { get; private set; }
        protected bool IsDarkTheme { get; set; }

        protected BasePage(string login, UserRole role)
        {
            UserLogin = login;
            UserRole = role;
            LoadTheme();
        }

        private async void LoadTheme()
        {
            try
            {
                IsDarkTheme = await UserSettingsService.IsDarkTheme(UserLogin);
                ApplyTheme();
            }
            catch (Exception) { }
        }

        protected void ApplyTheme()
        {
            BackgroundColor = IsDarkTheme ? Color.FromArgb("#1E1E1E") : Color.FromArgb("#E8F5E9");
        }

        protected async Task ToggleTheme()
        {
            await UserSettingsService.ToggleTheme(UserLogin);
            IsDarkTheme = await UserSettingsService.IsDarkTheme(UserLogin);
            ApplyTheme();
            var newPage = CreateNewInstance();
            await Navigation.PushAsync(newPage);
            Navigation.RemovePage(this);
        }

        protected abstract Page CreateNewInstance();

        protected async Task ShowSettings()
        {
            await Navigation.PushAsync(new UserSettingsPage(UserLogin, UserRole));
        }

        protected async Task ShowHelpManual()
        {
            string roleName = UserRole switch
            {
                UserRole.Администратор => "Администратор",
                UserRole.Мастер => "Мастер",
                UserRole.Слесарь => "Слесарь",
                _ => "Пользователь"
            };
            string userName = await GetUserName();
            await Navigation.PushAsync(new HelpManualPage(UserLogin, roleName, userName));
        }

        // Метод для перехода к обращениям
        protected async Task ShowMyTickets()
        {
            await Navigation.PushAsync(new UserTicketListPage(UserLogin, UserRole));
        }

        private async Task<string> GetUserName()
        {
            var user = await UserService.GetUserByLogin(UserLogin);
            return user?.FullName ?? UserLogin;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            AddToolbarItems();
        }

        private void AddToolbarItems()
        {
            ToolbarItems.Clear();

            // Кнопка темы
            var themeItem = new ToolbarItem { Text = "🌓", Priority = 0, Order = ToolbarItemOrder.Primary };
            themeItem.Clicked += async (s, e) => await ToggleTheme();
            ToolbarItems.Add(themeItem);

            // Кнопка помощи с переходом к обращениям
            var helpItem = new ToolbarItem { Text = "❓", Priority = 1, Order = ToolbarItemOrder.Primary };
            helpItem.Clicked += async (s, e) => await ShowMyTickets();
            ToolbarItems.Add(helpItem);

            // Кнопка настроек
            var settingsItem = new ToolbarItem { Text = "⚙️", Priority = 2, Order = ToolbarItemOrder.Primary };
            settingsItem.Clicked += async (s, e) => await ShowSettings();
            ToolbarItems.Add(settingsItem);
        }
    }
}