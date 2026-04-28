using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using System;
using System.Threading.Tasks;
using Zikr2.Services;

namespace Zikr2.Pages
{
    public class EditReportPage : ContentPage
    {
        private string _reportPath;
        private Editor reportEditor;
        private string _originalContent;

        public EditReportPage(string reportPath)
        {
            _reportPath = reportPath;
            Title = "Редактирование отчета";
            BackgroundColor = Color.FromArgb("#F5F5F5");

            LoadContent();
        }

        private async void LoadContent()
        {
            try
            {
                _originalContent = await System.IO.File.ReadAllTextAsync(_reportPath);
                BuildUI();
            }
            catch (Exception ex)
            {
                await this.DisplayAlert("Ошибка", ex.Message, "OK");
                await Navigation.PopAsync();
            }
        }

        private void BuildUI()
        {
            var title = new Label
            {
                Text = "✏️ РЕДАКТИРОВАНИЕ ОТЧЕТА",
                FontSize = 24,
                FontAttributes = FontAttributes.Bold,
                HorizontalOptions = LayoutOptions.Center,
                TextColor = Color.FromArgb("#2C3E50"),
                Margin = new Thickness(0, 20, 0, 10)
            };

            reportEditor = new Editor
            {
                Text = _originalContent,
                BackgroundColor = Colors.White,
                HeightRequest = 400,
                FontSize = 14,
                Margin = new Thickness(20, 10)
            };

            var buttonsLayout = new HorizontalStackLayout
            {
                Spacing = 10,
                HorizontalOptions = LayoutOptions.Center,
                Margin = new Thickness(0, 10, 0, 20)
            };

            var btnCancel = new Button
            {
                Text = "ОТМЕНА",
                BackgroundColor = Color.FromArgb("#95A5A6"),
                TextColor = Colors.White,
                HeightRequest = 50,
                CornerRadius = 25,
                WidthRequest = 120,
                FontAttributes = FontAttributes.Bold
            };
            btnCancel.Clicked += async (s, e) => await Navigation.PopAsync();

            var btnSave = new Button
            {
                Text = "СОХРАНИТЬ",
                BackgroundColor = Color.FromArgb("#2ECC71"),
                TextColor = Colors.White,
                HeightRequest = 50,
                CornerRadius = 25,
                WidthRequest = 120,
                FontAttributes = FontAttributes.Bold
            };
            btnSave.Clicked += OnSaveClicked;

            var btnShare = new Button
            {
                Text = "📤 ОТПРАВИТЬ",
                BackgroundColor = Color.FromArgb("#3498DB"),
                TextColor = Colors.White,
                HeightRequest = 50,
                CornerRadius = 25,
                WidthRequest = 120,
                FontAttributes = FontAttributes.Bold,
                Margin = new Thickness(0, 0, 0, 20)
            };
            btnShare.Clicked += OnShareClicked;

            buttonsLayout.Children.Add(btnCancel);
            buttonsLayout.Children.Add(btnSave);

            Content = new ScrollView
            {
                Content = new VerticalStackLayout
                {
                    Children = { title, reportEditor, buttonsLayout, btnShare }
                }
            };
        }

        private async void OnSaveClicked(object? sender, EventArgs e)
        {
            try
            {
                await System.IO.File.WriteAllTextAsync(_reportPath, reportEditor.Text);
                await this.DisplayAlert("Успех", "Отчет сохранен", "OK");
                await Navigation.PopAsync();
            }
            catch (Exception ex)
            {
                await this.DisplayAlert("Ошибка", ex.Message, "OK");
            }
        }

        private async void OnShareClicked(object? sender, EventArgs e)
        {
            try
            {
                // Сначала сохраняем
                await System.IO.File.WriteAllTextAsync(_reportPath, reportEditor.Text);

                // Отправляем
                await Share.Default.RequestAsync(new ShareFileRequest
                {
                    Title = "Отправка отчета",
                    File = new ShareFile(_reportPath)
                });
            }
            catch (Exception ex)
            {
                await this.DisplayAlert("Ошибка отправки",
                    "Не удалось отправить файл. Попробуйте сохранить и отправить вручную.", "OK");

                // Показываем путь к файлу
                await this.DisplayAlert("Путь к файлу",
                    $"Файл сохранен:\n{_reportPath}\n\nВы можете отправить его вручную", "OK");
            }
        }
    }
}