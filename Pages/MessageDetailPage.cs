using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using System;
using System.Threading.Tasks;
using Zikr2.Services;
using Zikr2.Models;
using Zikr2.Services;

namespace Zikr2.Pages
{
    public class MessageDetailPage : ContentPage
    {
        private Message _message;
        private string _login;
        private UserRole _role;

        public MessageDetailPage(Message message, string login, UserRole role)
        {
            _message = message;
            _login = login;
            _role = role;
            Title = "Сообщение";
            BackgroundColor = UserSettingsService.GetBackgroundColor(_login);
            BuildUI();
        }

        private void BuildUI()
        {
            var card = new Border
            {
                BackgroundColor = UserSettingsService.GetCardColor(_login),
                Padding = 20,
                Margin = new Thickness(20, 20),
                StrokeThickness = 0,
                StrokeShape = new RoundRectangle { CornerRadius = 15 },
                Content = new VerticalStackLayout
                {
                    Spacing = 10,
                    Children =
                    {
                        new Label { Text = _message.Subject, FontSize = 20, FontAttributes = FontAttributes.Bold, TextColor = UserSettingsService.GetTextColor(_login) },
                        new Label { Text = $"От: {_message.FromUser}", FontSize = 14, TextColor = Color.FromArgb("#7F8C8D") },
                        new Label { Text = $"Дата: {_message.SentDate:dd.MM.yyyy HH:mm}", FontSize = 14, TextColor = Color.FromArgb("#7F8C8D") },
                        new BoxView { HeightRequest = 1, Color = Color.FromArgb("#ECF0F1"), Margin = new Thickness(0, 10) },
                        new Label { Text = _message.Content, FontSize = 16, TextColor = UserSettingsService.GetTextColor(_login) }
                    }
                }
            };

            var replyEditor = new Editor { Placeholder = "Введите ответ...", BackgroundColor = Color.FromArgb("#ECF0F1"), HeightRequest = 100, Margin = new Thickness(20, 10), IsVisible = _role == UserRole.Администратор };
            var replyBtn = new Button { Text = "ОТВЕТИТЬ", BackgroundColor = Color.FromArgb("#4CAF50"), TextColor = Colors.White, HeightRequest = 50, CornerRadius = 25, FontAttributes = FontAttributes.Bold, Margin = new Thickness(40, 5, 40, 10), IsVisible = _role == UserRole.Администратор };
            var deleteBtn = new Button { Text = "УДАЛИТЬ", BackgroundColor = Color.FromArgb("#D32F2F"), TextColor = Colors.White, HeightRequest = 50, CornerRadius = 25, FontAttributes = FontAttributes.Bold, Margin = new Thickness(40, 5, 40, 10) };
            var backBtn = new Button { Text = "НАЗАД", BackgroundColor = Color.FromArgb("#95A5A6"), TextColor = Colors.White, HeightRequest = 50, CornerRadius = 25, FontAttributes = FontAttributes.Bold, Margin = new Thickness(40, 5, 40, 30) };

            replyBtn.Clicked += async (s, e) => await OnReplyClicked(replyEditor.Text);
            deleteBtn.Clicked += OnDeleteClicked;
            backBtn.Clicked += async (s, e) => await Navigation.PopAsync();

            Content = new ScrollView { Content = new VerticalStackLayout { Children = { card, replyEditor, replyBtn, deleteBtn, backBtn } } };
        }

        private async Task OnReplyClicked(string replyText)
        {
            if (string.IsNullOrWhiteSpace(replyText)) { await DisplayAlert("Ошибка", "Введите текст ответа", "OK"); return; }
            var replyMessage = new Message { FromUser = _login, ToUser = _message.FromUser, Subject = $"Re: {_message.Subject}", Content = replyText, IsUrgent = false };
            await MessageService.SendMessage(replyMessage);
            await DisplayAlert("Успех", "Ответ отправлен", "OK");
            await Navigation.PopAsync();
        }

        private async void OnDeleteClicked(object? sender, EventArgs e)
        {
            if (await DisplayAlert("Удаление", "Удалить сообщение?", "Да", "Нет"))
            {
                await MessageService.DeleteMessage(_message.Id);
                await Navigation.PopAsync();
            }
        }
    }
}