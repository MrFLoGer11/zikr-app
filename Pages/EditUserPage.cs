using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using System;
using Zikr2.Models;
using Zikr2.Services;

namespace Zikr2.Pages
{
    public class EditUserPage : ContentPage
    {
        private User? _user;
        private Entry loginEntry;
        private Entry passwordEntry;
        private Entry fullNameEntry;
        private Entry phoneEntry;
        private Entry emailEntry;
        private Picker rolePicker;
        private Switch activeSwitch;

        public EditUserPage(User? user)
        {
            _user = user;
            Title = user == null ? "Новый пользователь" : "Редактирование";
            BackgroundColor = Color.FromArgb("#F5F5F5");
            BuildUI();
        }

        private void BuildUI()
        {
            var title = new Label
            {
                Text = _user == null ? "➕ НОВЫЙ ПОЛЬЗОВАТЕЛЬ" : "✏️ РЕДАКТИРОВАНИЕ",
                FontSize = 24,
                FontAttributes = FontAttributes.Bold,
                HorizontalOptions = LayoutOptions.Center,
                TextColor = Color.FromArgb("#2C3E50"),
                Margin = new Thickness(0, 20, 0, 20)
            };

            var formBorder = new Border
            {
                BackgroundColor = Colors.White,
                Padding = 20,
                Margin = new Thickness(20, 0, 20, 20),
                StrokeThickness = 0,
                StrokeShape = new RoundRectangle { CornerRadius = 15 }
            };

            loginEntry = new Entry { Placeholder = "Логин", BackgroundColor = Color.FromArgb("#ECF0F1"), HeightRequest = 45, Margin = new Thickness(0, 0, 0, 10), Text = _user?.Login ?? "" };
            passwordEntry = new Entry { Placeholder = _user == null ? "Пароль" : "Новый пароль (оставьте пустым)", IsPassword = true, BackgroundColor = Color.FromArgb("#ECF0F1"), HeightRequest = 45, Margin = new Thickness(0, 0, 0, 10) };
            fullNameEntry = new Entry { Placeholder = "ФИО", BackgroundColor = Color.FromArgb("#ECF0F1"), HeightRequest = 45, Margin = new Thickness(0, 0, 0, 10), Text = _user?.FullName ?? "" };
            phoneEntry = new Entry { Placeholder = "Телефон", BackgroundColor = Color.FromArgb("#ECF0F1"), HeightRequest = 45, Margin = new Thickness(0, 0, 0, 10), Text = _user?.Phone ?? "" };
            emailEntry = new Entry { Placeholder = "Email", Keyboard = Keyboard.Email, BackgroundColor = Color.FromArgb("#ECF0F1"), HeightRequest = 45, Margin = new Thickness(0, 0, 0, 10), Text = _user?.Email ?? "" };

            rolePicker = new Picker { Title = "Роль", BackgroundColor = Color.FromArgb("#ECF0F1"), HeightRequest = 45, Margin = new Thickness(0, 0, 0, 10) };
            rolePicker.Items.Add("Администратор");
            rolePicker.Items.Add("Мастер");
            rolePicker.Items.Add("Слесарь");
            if (_user != null) rolePicker.SelectedIndex = (int)_user.Role;

            activeSwitch = new Switch { IsToggled = _user?.IsActive ?? true, ThumbColor = Colors.White, OnColor = Color.FromArgb("#2ECC71") };

            formBorder.Content = new VerticalStackLayout
            {
                Spacing = 5,
                Children =
                {
                    new Label { Text = "Логин:", FontAttributes = FontAttributes.Bold }, loginEntry,
                    new Label { Text = "Пароль:", FontAttributes = FontAttributes.Bold }, passwordEntry,
                    new Label { Text = "ФИО:", FontAttributes = FontAttributes.Bold }, fullNameEntry,
                    new Label { Text = "Телефон:", FontAttributes = FontAttributes.Bold }, phoneEntry,
                    new Label { Text = "Email:", FontAttributes = FontAttributes.Bold }, emailEntry,
                    new Label { Text = "Роль:", FontAttributes = FontAttributes.Bold }, rolePicker,
                    new HorizontalStackLayout { Spacing = 10, Children = { new Label { Text = "Активен:", FontAttributes = FontAttributes.Bold, VerticalOptions = LayoutOptions.Center }, activeSwitch } }
                }
            };

            var btnCancel = new Button { Text = "ОТМЕНА", BackgroundColor = Color.FromArgb("#95A5A6"), TextColor = Colors.White, HeightRequest = 50, CornerRadius = 25, WidthRequest = 120, FontAttributes = FontAttributes.Bold };
            btnCancel.Clicked += async (s, e) => await Navigation.PopAsync();
            var btnSave = new Button { Text = "СОХРАНИТЬ", BackgroundColor = Color.FromArgb("#2ECC71"), TextColor = Colors.White, HeightRequest = 50, CornerRadius = 25, WidthRequest = 120, FontAttributes = FontAttributes.Bold };
            btnSave.Clicked += OnSaveClicked;

            Content = new ScrollView
            {
                Content = new VerticalStackLayout
                {
                    Spacing = 0,
                    Children = { title, formBorder, new HorizontalStackLayout { Spacing = 10, HorizontalOptions = LayoutOptions.Center, Margin = new Thickness(0, 0, 0, 20), Children = { btnCancel, btnSave } } }
                }
            };
        }

        private async void OnSaveClicked(object? sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(loginEntry.Text)) { await DisplayAlert("Ошибка", "Введите логин", "OK"); return; }
                if (_user == null && string.IsNullOrWhiteSpace(passwordEntry.Text)) { await DisplayAlert("Ошибка", "Введите пароль", "OK"); return; }
                if (string.IsNullOrWhiteSpace(fullNameEntry.Text)) { await DisplayAlert("Ошибка", "Введите ФИО", "OK"); return; }
                if (rolePicker.SelectedIndex == -1) { await DisplayAlert("Ошибка", "Выберите роль", "OK"); return; }

                if (_user == null)
                {
                    var newUser = new User
                    {
                        Login = loginEntry.Text,
                        Password = passwordEntry.Text,
                        FullName = fullNameEntry.Text,
                        Phone = phoneEntry.Text ?? "",
                        Email = emailEntry.Text ?? "",
                        Role = (UserRole)rolePicker.SelectedIndex,
                        IsActive = activeSwitch.IsToggled
                    };
                    await UserService.AddUser(newUser);
                    await DisplayAlert("Успех", "Пользователь добавлен", "OK");
                }
                else
                {
                    _user.Login = loginEntry.Text;
                    if (!string.IsNullOrWhiteSpace(passwordEntry.Text)) _user.Password = passwordEntry.Text;
                    _user.FullName = fullNameEntry.Text;
                    _user.Phone = phoneEntry.Text ?? "";
                    _user.Email = emailEntry.Text ?? "";
                    _user.Role = (UserRole)rolePicker.SelectedIndex;
                    _user.IsActive = activeSwitch.IsToggled;
                    await UserService.UpdateUser(_user);
                    await DisplayAlert("Успех", "Данные сохранены", "OK");
                }
                await Navigation.PopAsync();
            }
            catch (Exception ex) { await DisplayAlert("Ошибка", ex.Message, "OK"); }
        }
    }
}