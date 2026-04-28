using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using System;
using System.Threading.Tasks;
using Zikr2.Models;
using Zikr2.Services;

namespace Zikr2.Pages
{
    public class UserSettingsPage : ContentPage
    {
        private string _login;
        private UserRole _role;
        private Switch themeSwitch;
        private Picker languagePicker;
        private Switch notificationsSwitch;
        private Switch soundSwitch;
        private Label themePreviewLabel;

        public UserSettingsPage(string login, UserRole role)
        {
            _login = login;
            _role = role;
            Title = "Настройки";
            BuildUI();
            LoadSettings();
            ToolbarItems.Add(new ToolbarItem { Text = "🌓", Order = ToolbarItemOrder.Primary, Priority = 0, Command = new Command(async () => await ToggleTheme()) });
        }

        private void BuildUI()
        {
            ApplyTheme();

            var title = new Label
            {
                Text = "⚙️ НАСТРОЙКИ",
                FontSize = 24,
                FontAttributes = FontAttributes.Bold,
                HorizontalOptions = LayoutOptions.Center,
                Margin = new Thickness(0, 20, 0, 20)
            };

            // Тема
            var themeCard = CreateSettingsCard("Тема оформления");
            themeSwitch = new Switch { ThumbColor = Colors.White, OnColor = Color.FromArgb("#3498DB") };
            themeSwitch.Toggled += OnThemeToggled;
            themePreviewLabel = new Label { Text = "Светлая тема", FontSize = 14 };

            var themeRow = new HorizontalStackLayout
            {
                Spacing = 10,
                HorizontalOptions = LayoutOptions.FillAndExpand,
                Children =
                {
                    new Label { Text = "Темная тема", VerticalOptions = LayoutOptions.Center, HorizontalOptions = LayoutOptions.StartAndExpand },
                    themeSwitch,
                    themePreviewLabel
                }
            };
            themeCard.Content = themeRow;

            // Язык
            var languageCard = CreateSettingsCard("Язык / Language");
            languagePicker = new Picker { Title = "Выберите язык", BackgroundColor = Colors.White, HeightRequest = 45 };
            languagePicker.Items.Add("Русский");
            languagePicker.Items.Add("English");
            languagePicker.SelectedIndexChanged += OnLanguageChanged;

            var languageRow = new HorizontalStackLayout
            {
                Spacing = 10,
                HorizontalOptions = LayoutOptions.FillAndExpand,
                Children =
                {
                    new Label { Text = "Язык интерфейса:", VerticalOptions = LayoutOptions.Center, HorizontalOptions = LayoutOptions.StartAndExpand },
                    languagePicker
                }
            };
            languageCard.Content = languageRow;

            // Уведомления
            var notificationsCard = CreateSettingsCard("Уведомления");
            notificationsSwitch = new Switch { ThumbColor = Colors.White, OnColor = Color.FromArgb("#2ECC71") };

            var notificationsRow = new HorizontalStackLayout
            {
                Spacing = 10,
                HorizontalOptions = LayoutOptions.FillAndExpand,
                Children =
                {
                    new Label { Text = "Включить уведомления", VerticalOptions = LayoutOptions.Center, HorizontalOptions = LayoutOptions.StartAndExpand },
                    notificationsSwitch
                }
            };
            notificationsCard.Content = notificationsRow;

            // Звук
            var soundCard = CreateSettingsCard("Звук");
            soundSwitch = new Switch { ThumbColor = Colors.White, OnColor = Color.FromArgb("#F39C12") };

            var soundRow = new HorizontalStackLayout
            {
                Spacing = 10,
                HorizontalOptions = LayoutOptions.FillAndExpand,
                Children =
                {
                    new Label { Text = "Звуковые оповещения", VerticalOptions = LayoutOptions.Center, HorizontalOptions = LayoutOptions.StartAndExpand },
                    soundSwitch
                }
            };
            soundCard.Content = soundRow;

            var btnSave = new Button
            {
                Text = "СОХРАНИТЬ",
                BackgroundColor = Color.FromArgb("#2ECC71"),
                TextColor = Colors.White,
                HeightRequest = 50,
                CornerRadius = 25,
                FontAttributes = FontAttributes.Bold,
                Margin = new Thickness(40, 20, 40, 10)
            };
            btnSave.Clicked += OnSaveClicked;

            var btnBack = new Button
            {
                Text = "НАЗАД",
                BackgroundColor = Color.FromArgb("#95A5A6"),
                TextColor = Colors.White,
                HeightRequest = 50,
                CornerRadius = 25,
                FontAttributes = FontAttributes.Bold,
                Margin = new Thickness(40, 5, 40, 30)
            };
            btnBack.Clicked += async (s, e) => await Navigation.PopAsync();

            Content = new ScrollView
            {
                Content = new VerticalStackLayout
                {
                    Spacing = 5,
                    Children = { title, themeCard, languageCard, notificationsCard, soundCard, btnSave, btnBack }
                }
            };
        }

        private void ApplyTheme() => BackgroundColor = UserSettingsService.GetBackgroundColor(_login);

        private Border CreateSettingsCard(string title)
        {
            var border = new Border
            {
                BackgroundColor = UserSettingsService.GetCardColor(_login),
                Padding = 15,
                Margin = new Thickness(20, 5),
                StrokeThickness = 0,
                StrokeShape = new RoundRectangle { CornerRadius = 10 }
            };

            var titleLabel = new Label
            {
                Text = title,
                FontSize = 16,
                FontAttributes = FontAttributes.Bold,
                TextColor = UserSettingsService.GetTextColor(_login),
                Margin = new Thickness(0, 0, 0, 10)
            };

            var stack = new VerticalStackLayout();
            stack.Children.Add(titleLabel);
            border.Content = stack;

            return border;
        }

        private async void OnThemeToggled(object? sender, ToggledEventArgs e)
        {
            await UserSettingsService.ToggleTheme(_login);
            themePreviewLabel.Text = e.Value ? "Темная тема" : "Светлая тема";
            ApplyTheme();
        }

        private void OnLanguageChanged(object? sender, EventArgs e)
        {
            themePreviewLabel.Text = languagePicker.SelectedIndex == 0 ? "Светлая тема" : "Light theme";
        }

        private async void LoadSettings()
        {
            var settings = await UserSettingsService.GetUserSettings(_login);
            themeSwitch.IsToggled = settings.IsDarkTheme;
            notificationsSwitch.IsToggled = settings.NotificationsEnabled;
            soundSwitch.IsToggled = settings.SoundEnabled;
            languagePicker.SelectedIndex = settings.Language == "ru" ? 0 : 1;
            themePreviewLabel.Text = settings.IsDarkTheme ? "Темная тема" : "Светлая тема";
        }

        private async void OnSaveClicked(object? sender, EventArgs e)
        {
            try
            {
                var settings = await UserSettingsService.GetUserSettings(_login);
                settings.IsDarkTheme = themeSwitch.IsToggled;
                settings.NotificationsEnabled = notificationsSwitch.IsToggled;
                settings.SoundEnabled = soundSwitch.IsToggled;
                settings.Language = languagePicker.SelectedIndex == 0 ? "ru" : "en";
                await UserSettingsService.SaveUserSettings(settings);
                await DisplayAlert("Успех", "Настройки сохранены", "OK");
                await Navigation.PopAsync();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", ex.Message, "OK");
            }
        }

        private async Task ToggleTheme()
        {
            await UserSettingsService.ToggleTheme(_login);
            await DisplayAlert("Тема", "Тема изменена. Перезапустите страницу для применения.", "OK");
            await Navigation.PopAsync();
            await Navigation.PushAsync(new UserSettingsPage(_login, _role));
        }
    }
}