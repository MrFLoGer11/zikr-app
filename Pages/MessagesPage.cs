using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using System;
using System.Linq;
using System.Threading.Tasks;
using Zikr2.Pages;
using Zikr2.Services;
using Zikr2.Models;
using Zikr2.Services;

namespace Zikr2.Pages
{
    public class MessagesPage : ContentPage
    {
        private string _login;
        private UserRole _role;
        private CollectionView messagesCollectionView;
        private Label resultLabel;

        public MessagesPage(string login, UserRole role)
        {
            _login = login;
            _role = role;
            Title = "Сообщения";
            BackgroundColor = UserSettingsService.GetBackgroundColor(_login);
            BuildUI();
            LoadMessages();
        }

        private void BuildUI()
        {
            var title = new Label { Text = "💬 СООБЩЕНИЯ", FontSize = 24, FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.Center, TextColor = UserSettingsService.GetTextColor(_login), Margin = new Thickness(0, 20, 0, 10) };
            var btnRefresh = new Button { Text = "🔄 ОБНОВИТЬ", BackgroundColor = Color.FromArgb("#4CAF50"), TextColor = Colors.White, HeightRequest = 40, CornerRadius = 20, FontSize = 14, FontAttributes = FontAttributes.Bold, Margin = new Thickness(20, 5) };
            btnRefresh.Clicked += (s, e) => LoadMessages();
            resultLabel = new Label { Text = "Загрузка...", HorizontalOptions = LayoutOptions.Center, FontSize = 16, TextColor = UserSettingsService.GetTextColor(_login), Margin = new Thickness(20, 20) };

            messagesCollectionView = new CollectionView
            {
                Margin = new Thickness(20, 10),
                ItemTemplate = new DataTemplate(() =>
                {
                    var fromLabel = new Label { FontSize = 16, FontAttributes = FontAttributes.Bold, TextColor = UserSettingsService.GetTextColor(_login) };
                    fromLabel.SetBinding(Label.TextProperty, "FromUser");
                    var subjectLabel = new Label { FontSize = 14, TextColor = Color.FromArgb("#7F8C8D") };
                    subjectLabel.SetBinding(Label.TextProperty, "Subject");
                    var dateLabel = new Label { FontSize = 12, TextColor = Color.FromArgb("#95A5A6") };
                    dateLabel.SetBinding(Label.TextProperty, new Binding("SentDate", stringFormat: "{0:dd.MM.yyyy HH:mm}"));
                    return new Border
                    {
                        BackgroundColor = UserSettingsService.GetCardColor(_login),
                        Padding = 5,
                        Margin = new Thickness(0, 5),
                        StrokeThickness = 0,
                        StrokeShape = new RoundRectangle { CornerRadius = 10 },
                        Content = new StackLayout { Padding = 10, Children = { fromLabel, subjectLabel, dateLabel } }
                    };
                })
            };
            messagesCollectionView.SelectionChanged += async (s, e) =>
            {
                if (e.CurrentSelection.FirstOrDefault() is Message message)
                {
                    await MessageService.MarkAsRead(message.Id);
                    await Navigation.PushAsync(new MessageDetailPage(message, _login, _role));
                }
            };

            var backBtn = new Button { Text = "НАЗАД", BackgroundColor = Color.FromArgb("#95A5A6"), TextColor = Colors.White, HeightRequest = 50, CornerRadius = 25, FontAttributes = FontAttributes.Bold, Margin = new Thickness(40, 10, 40, 30) };
            backBtn.Clicked += async (s, e) => await Navigation.PopAsync();

            Content = new ScrollView { Content = new VerticalStackLayout { Children = { title, btnRefresh, resultLabel, messagesCollectionView, backBtn } } };
        }

        private async void LoadMessages()
        {
            try
            {
                resultLabel.Text = "Загрузка...";
                resultLabel.IsVisible = true;
                messagesCollectionView.IsVisible = false;
                var messages = await MessageService.GetInbox(_login);
                if (messages != null && messages.Any())
                {
                    messagesCollectionView.ItemsSource = messages;
                    messagesCollectionView.IsVisible = true;
                    resultLabel.IsVisible = false;
                    int unread = await MessageService.GetUnreadCount(_login);
                    if (unread > 0) await DisplayAlert("Новые сообщения", $"У вас {unread} непрочитанных сообщений", "OK");
                }
                else { resultLabel.Text = "Нет сообщений"; resultLabel.IsVisible = true; messagesCollectionView.IsVisible = false; }
            }
            catch (Exception) { resultLabel.Text = "Ошибка загрузки"; resultLabel.IsVisible = true; messagesCollectionView.IsVisible = false; }
        }
    }
}