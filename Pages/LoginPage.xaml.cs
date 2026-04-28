using Microsoft.Maui.Controls;
using System;
using System.Threading.Tasks;
using Zikr2.Models;
using Zikr2.Services;

namespace Zikr2.Pages
{
    public partial class LoginPage : ContentPage
    {
        private bool _agreementShown = false;

        public LoginPage()
        {
            InitializeComponent();
            messageLabel.IsVisible = false;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            if (!_agreementShown)
            {
                _agreementShown = true;
                bool agreed = await ShowUserAgreement();
                if (!agreed)
                {
                    Environment.Exit(0);
                }
            }
        }

        private async Task<bool> ShowUserAgreement()
        {
            var agreementPage = new UserAgreementPage();
            await Navigation.PushModalAsync(agreementPage);
            bool agreed = await agreementPage.WaitForAgreement();
            await Navigation.PopModalAsync();
            return agreed;
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            string login = emailEntry?.Text?.Trim() ?? string.Empty;
            string password = passwordEntry?.Text ?? string.Empty;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                ShowError("Введите логин и пароль");
                return;
            }

            messageLabel.IsVisible = false;

            // Показываем индикатор загрузки
            var btn = sender as Button;
            btn.IsEnabled = false;
            btn.Text = "⏳ ВХОД...";

            bool isValid = await UserService.ValidateUser(login, password);

            if (isValid)
            {
                var user = await UserService.GetUserByLogin(login);
                if (user != null && user.IsActive)
                {
                    // Сохраняем текущего пользователя
                    App.CurrentUser = user;

                    switch (user.Role)
                    {
                        case UserRole.Администратор:
                            await Navigation.PushAsync(new AdminPage(user.Login));
                            break;
                        case UserRole.Мастер:
                            await Navigation.PushAsync(new MasterPage(user.Login));
                            break;
                        case UserRole.Слесарь:
                            await Navigation.PushAsync(new EmployeePage(user.Login));
                            break;
                    }

                    // Очищаем поля
                    emailEntry.Text = "";
                    passwordEntry.Text = "";
                }
                else
                {
                    ShowError("Пользователь заблокирован");
                }
            }
            else
            {
                ShowError("Неверный логин или пароль");
            }

            btn.IsEnabled = true;
            btn.Text = "ВОЙТИ";
        }

        private void ShowError(string message)
        {
            messageLabel.Text = message;
            messageLabel.IsVisible = true;

            // Анимация встряски для полей
            emailEntry.ScaleTo(1.05, 100);
            emailEntry.ScaleTo(1, 100);
            passwordEntry.ScaleTo(1.05, 100);
            passwordEntry.ScaleTo(1, 100);
        }
    }
}