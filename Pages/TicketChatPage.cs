using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using System;
using System.Linq;
using System.Threading.Tasks;
using Zikr2.Services;
using Zikr2.Models;
using Zikr2.Services;

namespace Zikr2.Pages
{
    public class TicketChatPage : ContentPage
    {
        private string _login;
        private string _fullName;
        private UserRole _role;
        private Ticket? _ticket;
        private CollectionView messagesView;
        private Editor messageEditor;
        private Button btnSend;
        private Button btnResolve;
        private Label statusLabel;

        public TicketChatPage(string login, string fullName, UserRole role, Ticket? ticket = null)
        {
            _login = login;
            _fullName = fullName;
            _role = role;
            _ticket = ticket;
            Title = ticket != null ? ticket.Subject : "Новое обращение";
            BackgroundColor = UserSettingsService.GetBackgroundColor(_login);
            BuildUI();
            if (ticket != null) LoadMessages();
        }

        private void BuildUI()
        {
            var headerBorder = new Border
            {
                BackgroundColor = Color.FromArgb("#2E7D32"),
                Padding = new Thickness(15, 15),
                StrokeThickness = 0,
                StrokeShape = new RoundRectangle { CornerRadius = 0 },
                Margin = new Thickness(0, 0, 0, 10)
            };
            statusLabel = new Label { FontSize = 14, FontAttributes = FontAttributes.Bold, TextColor = Colors.White, HorizontalOptions = LayoutOptions.Center };
            headerBorder.Content = statusLabel;

            messagesView = new CollectionView
            {
                Margin = new Thickness(10, 5, 10, 5),
                HeightRequest = 400,
                ItemTemplate = new DataTemplate(() =>
                {
                    var messageBorder = new Border { Padding = 12, Margin = new Thickness(0, 5), StrokeThickness = 0, StrokeShape = new RoundRectangle { CornerRadius = 12 } };
                    var messageLabel = new Label { FontSize = 14 };
                    messageLabel.SetBinding(Label.TextProperty, "Message");
                    var dateLabel = new Label { FontSize = 10, TextColor = Color.FromArgb("#95A5A6"), Margin = new Thickness(0, 5, 0, 0) };
                    dateLabel.SetBinding(Label.TextProperty, new Binding("SentDate", stringFormat: "{0:dd.MM.yyyy HH:mm}"));
                    var authorLabel = new Label { FontSize = 11, FontAttributes = FontAttributes.Bold };
                    authorLabel.SetBinding(Label.TextProperty, "FromUser");
                    messageBorder.Content = new VerticalStackLayout { Spacing = 3, Children = { authorLabel, messageLabel, dateLabel } };
                    messageBorder.BindingContextChanged += (s, e) =>
                    {
                        if (s is Border border && border.BindingContext is TicketMessage msg)
                        {
                            if (msg.IsFromAdmin) { border.BackgroundColor = Color.FromArgb("#DCF8C6"); border.HorizontalOptions = LayoutOptions.Start; border.MaximumWidthRequest = 320; }
                            else { border.BackgroundColor = Color.FromArgb("#E8F5E9"); border.HorizontalOptions = LayoutOptions.End; border.MaximumWidthRequest = 320; }
                        }
                    };
                    return messageBorder;
                })
            };

            var inputCard = new Border
            {
                BackgroundColor = UserSettingsService.GetCardColor(_login),
                Padding = new Thickness(12, 10),
                Margin = new Thickness(10, 10, 10, 5),
                StrokeThickness = 0,
                StrokeShape = new RoundRectangle { CornerRadius = 15 }
            };
            messageEditor = new Editor { Placeholder = "Введите ваше сообщение...", BackgroundColor = Color.FromArgb("#ECF0F1"), HeightRequest = 70, Margin = new Thickness(0, 0, 0, 10) };
            var buttonsRow = new HorizontalStackLayout { Spacing = 10, HorizontalOptions = LayoutOptions.Center };
            btnSend = new Button { Text = "ОТПРАВИТЬ", BackgroundColor = Color.FromArgb("#2ECC71"), TextColor = Colors.White, HeightRequest = 45, CornerRadius = 22, WidthRequest = 130, FontAttributes = FontAttributes.Bold, FontSize = 13 };
            btnSend.Clicked += OnSendClicked;
            btnResolve = new Button { Text = "✅ ВОПРОС РЕШЁН", BackgroundColor = Color.FromArgb("#3498DB"), TextColor = Colors.White, HeightRequest = 45, CornerRadius = 22, WidthRequest = 170, FontAttributes = FontAttributes.Bold, FontSize = 13, IsVisible = false };
            btnResolve.Clicked += OnResolveClicked;
            var btnBack = new Button { Text = "НАЗАД", BackgroundColor = Color.FromArgb("#95A5A6"), TextColor = Colors.White, HeightRequest = 45, CornerRadius = 22, WidthRequest = 100, FontAttributes = FontAttributes.Bold, FontSize = 13 };
            btnBack.Clicked += async (s, e) => await Navigation.PopAsync();
            buttonsRow.Children.Add(btnSend);
            buttonsRow.Children.Add(btnResolve);
            buttonsRow.Children.Add(btnBack);
            inputCard.Content = new VerticalStackLayout { Spacing = 5, Children = { messageEditor, buttonsRow } };

            Content = new ScrollView { Content = new VerticalStackLayout { Spacing = 0, Children = { headerBorder, messagesView, inputCard } } };
        }

        private void LoadMessages()
        {
            if (_ticket == null) return;
            string statusText = _ticket.Status switch { TicketStatus.Открыто => "🟡 Ожидайте ответа администратора", TicketStatus.В_работе => "🟢 Администратор ответил! Подтвердите, решён ли вопрос.", TicketStatus.Закрыто => "✅ Обращение закрыто. Спасибо!", _ => "⚪ Архив" };
            statusLabel.Text = statusText;
            if (_role == UserRole.Администратор) { btnSend.IsVisible = true; btnResolve.IsVisible = false; messageEditor.IsVisible = true; messageEditor.Placeholder = "Введите ответ сотруднику..."; }
            else { btnResolve.IsVisible = (_ticket.Status == TicketStatus.В_работе); btnSend.IsVisible = (_ticket.Status != TicketStatus.Закрыто); messageEditor.IsVisible = (_ticket.Status != TicketStatus.Закрыто); messageEditor.Placeholder = "Введите ваше сообщение..."; }
            messagesView.ItemsSource = _ticket.Messages.OrderBy(m => m.SentDate);
        }

        private async void OnSendClicked(object? sender, EventArgs e)
        {
            string message = messageEditor.Text;
            if (string.IsNullOrWhiteSpace(message)) { await DisplayAlert("Ошибка", "Введите сообщение", "OK"); return; }
            if (_ticket == null)
            {
                string subject = message.Length > 50 ? message.Substring(0, 47) + "..." : message;
                int ticketId = await TicketService.CreateTicket(_login, _fullName, subject, message);
                _ticket = await TicketService.GetTicketById(ticketId);
                Title = subject;
                LoadMessages();
                messageEditor.Text = "";
                await DisplayAlert("Успех", "Ваше обращение отправлено администратору", "OK");
            }
            else
            {
                bool isFromAdmin = (_role == UserRole.Администратор);
                await TicketService.AddMessage(_ticket.Id, _login, message, isFromAdmin);
                _ticket = await TicketService.GetTicketById(_ticket.Id);
                LoadMessages();
                messageEditor.Text = "";
                await DisplayAlert("Успех", isFromAdmin ? "✅ Ответ на обращение отправлен" : "Сообщение отправлено", "OK");
            }
        }

        private async void OnResolveClicked(object? sender, EventArgs e)
        {
            if (_ticket == null) return;
            string answer = await DisplayActionSheet("Ваш вопрос решён?", "Отмена", null, "✅ Да, всё решено", "❌ Нет, нужна помощь");
            if (answer == "✅ Да, всё решено")
            {
                await TicketService.CloseTicketByUser(_ticket.Id);
                _ticket = await TicketService.GetTicketById(_ticket.Id);
                LoadMessages();
                await DisplayAlert("Успех", "Обращение закрыто. Спасибо за обратную связь!", "OK");
                await Navigation.PopAsync();
            }
            else if (answer == "❌ Нет, нужна помощь")
            {
                string additionalMessage = await DisplayPromptAsync("Уточните проблему", "Опишите подробнее, что не получается или что осталось нерешённым:", "Отправить", "Отмена", maxLength: 500);
                if (!string.IsNullOrWhiteSpace(additionalMessage))
                {
                    await TicketService.AddMessage(_ticket.Id, _login, additionalMessage, false);
                    _ticket = await TicketService.GetTicketById(_ticket.Id);
                    LoadMessages();
                    await DisplayAlert("Успех", "Ваше сообщение отправлено администратору", "OK");
                }
            }
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            BackgroundColor = UserSettingsService.GetBackgroundColor(_login);
            if (_ticket != null) LoadMessages();
        }
    }
}