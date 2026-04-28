using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using System;
using System.Threading.Tasks;
using  Zikr2.Models;
using Zikr2.Services;

namespace Zikr2.Pages
{
    public class SettingsPage : ContentPage
    {
        private Switch themeSwitch;
        private Switch notificationsSwitch;
        private Switch soundSwitch;
        private Switch backupSwitch;
        private Picker backupIntervalPicker;
        private Label themePreviewLabel;

        public SettingsPage()
        {
            Title = "Настройки";
            BackgroundColor = SettingsService.GetBackgroundColor();

            BuildUI();
            LoadSettings();
        }

        private void BuildUI()
        {
            var title = new Label
            {
                Text = "⚙️ НАСТРОЙКИ СИСТЕМЫ",
                FontSize = 24,
                FontAttributes = FontAttributes.Bold,
                HorizontalOptions = LayoutOptions.Center,
                TextColor = SettingsService.GetTextColor(),
                Margin = new Thickness(0, 30, 0, 20)
            };

            // Тема
            var themeCard = CreateSettingsCard("Тема оформления");
            themeSwitch = new Switch { ThumbColor = Colors.White, OnColor = Color.FromArgb("#3498DB") };
            themeSwitch.Toggled += OnThemeToggled;

            themePreviewLabel = new Label
            {
                Text = "Светлая тема",
                FontSize = 14,
                TextColor = SettingsService.GetTextColor()
            };

            var themeRow = new Grid
            {
                ColumnDefinitions = new ColumnDefinitionCollection
                {
                    new ColumnDefinition { Width = GridLength.Star },
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Auto }
                }
            };

            var themeLabel = new Label { Text = "Темная тема", TextColor = SettingsService.GetTextColor(), VerticalOptions = LayoutOptions.Center };
            themeRow.Children.Add(themeLabel);
            Grid.SetColumn(themeLabel, 0);

            themeRow.Children.Add(themeSwitch);
            Grid.SetColumn(themeSwitch, 1);

            themeRow.Children.Add(themePreviewLabel);
            Grid.SetColumn(themePreviewLabel, 2);

            themeCard.Content = themeRow;

            // Уведомления
            var notificationsCard = CreateSettingsCard("Уведомления");
            notificationsSwitch = new Switch { ThumbColor = Colors.White, OnColor = Color.FromArgb("#2ECC71") };

            var notificationsRow = new Grid
            {
                ColumnDefinitions = new ColumnDefinitionCollection
                {
                    new ColumnDefinition { Width = GridLength.Star },
                    new ColumnDefinition { Width = GridLength.Auto }
                }
            };

            var notificationsLabel = new Label { Text = "Включить уведомления", TextColor = SettingsService.GetTextColor(), VerticalOptions = LayoutOptions.Center };
            notificationsRow.Children.Add(notificationsLabel);
            Grid.SetColumn(notificationsLabel, 0);

            notificationsRow.Children.Add(notificationsSwitch);
            Grid.SetColumn(notificationsSwitch, 1);

            notificationsCard.Content = notificationsRow;

            // Звук
            var soundCard = CreateSettingsCard("Звук");
            soundSwitch = new Switch { ThumbColor = Colors.White, OnColor = Color.FromArgb("#F39C12") };

            var soundRow = new Grid
            {
                ColumnDefinitions = new ColumnDefinitionCollection
                {
                    new ColumnDefinition { Width = GridLength.Star },
                    new ColumnDefinition { Width = GridLength.Auto }
                }
            };

            var soundLabel = new Label { Text = "Звуковые оповещения", TextColor = SettingsService.GetTextColor(), VerticalOptions = LayoutOptions.Center };
            soundRow.Children.Add(soundLabel);
            Grid.SetColumn(soundLabel, 0);

            soundRow.Children.Add(soundSwitch);
            Grid.SetColumn(soundSwitch, 1);

            soundCard.Content = soundRow;

            // Бэкап
            var backupCard = CreateSettingsCard("Резервное копирование");
            backupSwitch = new Switch { ThumbColor = Colors.White, OnColor = Color.FromArgb("#9B59B6") };

            backupIntervalPicker = new Picker
            {
                Title = "Интервал",
                BackgroundColor = Colors.White,
                HeightRequest = 40
            };
            backupIntervalPicker.Items.Add("Каждый день");
            backupIntervalPicker.Items.Add("Каждые 3 дня");
            backupIntervalPicker.Items.Add("Каждую неделю");
            backupIntervalPicker.Items.Add("Каждые 2 недели");
            backupIntervalPicker.Items.Add("Каждый месяц");

            var backupRow = new Grid
            {
                RowDefinitions = new RowDefinitionCollection
                {
                    new RowDefinition { Height = GridLength.Auto },
                    new RowDefinition { Height = GridLength.Auto }
                },
                ColumnDefinitions = new ColumnDefinitionCollection
                {
                    new ColumnDefinition { Width = GridLength.Star },
                    new ColumnDefinition { Width = GridLength.Auto }
                }
            };

            var backupLabel = new Label { Text = "Автоматический бэкап", TextColor = SettingsService.GetTextColor(), VerticalOptions = LayoutOptions.Center };
            backupRow.Children.Add(backupLabel);
            Grid.SetRow(backupLabel, 0);
            Grid.SetColumn(backupLabel, 0);

            backupRow.Children.Add(backupSwitch);
            Grid.SetRow(backupSwitch, 0);
            Grid.SetColumn(backupSwitch, 1);

            var intervalLabel = new Label { Text = "Интервал:", TextColor = SettingsService.GetTextColor(), VerticalOptions = LayoutOptions.Center };
            backupRow.Children.Add(intervalLabel);
            Grid.SetRow(intervalLabel, 1);
            Grid.SetColumn(intervalLabel, 0);

            backupRow.Children.Add(backupIntervalPicker);
            Grid.SetRow(backupIntervalPicker, 1);
            Grid.SetColumn(backupIntervalPicker, 1);

            backupCard.Content = backupRow;

            // Кнопки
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
                    Children = { title, themeCard, notificationsCard, soundCard, backupCard, btnSave, btnBack }
                }
            };
        }

        private Border CreateSettingsCard(string title)
        {
            var border = new Border
            {
                BackgroundColor = SettingsService.GetCardColor(),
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
                TextColor = SettingsService.GetTextColor(),
                Margin = new Thickness(0, 0, 0, 10)
            };

            var stack = new VerticalStackLayout();
            stack.Children.Add(titleLabel);

            border.Content = stack;
            return border;
        }

        private async void OnThemeToggled(object? sender, ToggledEventArgs e)
        {
            await SettingsService.ToggleTheme();
            themePreviewLabel.Text = e.Value ? "Темная тема" : "Светлая тема";
            BackgroundColor = SettingsService.GetBackgroundColor();

            // Обновляем цвета на странице
            var content = Content as ScrollView;
            if (content?.Content is VerticalStackLayout layout)
            {
                foreach (var child in layout.Children)
                {
                    if (child is Label label && label != themePreviewLabel)
                    {
                        label.TextColor = SettingsService.GetTextColor();
                    }
                }
            }
        }

        private async void LoadSettings()
        {
            try
            {
                var settings = await SettingsService.GetSettings();
                themeSwitch.IsToggled = settings.IsDarkTheme;
                notificationsSwitch.IsToggled = settings.NotificationsEnabled;
                soundSwitch.IsToggled = settings.SoundEnabled;
                backupSwitch.IsToggled = settings.AutoBackup;

                int intervalIndex = settings.AutoBackupIntervalDays switch
                {
                    1 => 0,
                    3 => 1,
                    7 => 2,
                    14 => 3,
                    30 => 4,
                    _ => 2
                };
                backupIntervalPicker.SelectedIndex = intervalIndex;

                themePreviewLabel.Text = settings.IsDarkTheme ? "Темная тема" : "Светлая тема";
            }
            catch (Exception ex)
            {
                await this.DisplayAlert("Ошибка", ex.Message, "OK");
            }
        }

        private async void OnSaveClicked(object? sender, EventArgs e)
        {
            try
            {
                var settings = await SettingsService.GetSettings();
                settings.IsDarkTheme = themeSwitch.IsToggled;
                settings.NotificationsEnabled = notificationsSwitch.IsToggled;
                settings.SoundEnabled = soundSwitch.IsToggled;
                settings.AutoBackup = backupSwitch.IsToggled;

                settings.AutoBackupIntervalDays = backupIntervalPicker.SelectedIndex switch
                {
                    0 => 1,
                    1 => 3,
                    2 => 7,
                    3 => 14,
                    4 => 30,
                    _ => 7
                };

                await SettingsService.SaveSettings(settings);
                await this.DisplayAlert("Успех", "Настройки сохранены", "OK");
                await Navigation.PopAsync();
            }
            catch (Exception ex)
            {
                await this.DisplayAlert("Ошибка", ex.Message, "OK");
            }
        }
    }
}