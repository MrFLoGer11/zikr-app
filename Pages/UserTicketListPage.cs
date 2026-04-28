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
    public class UserTicketListPage : ContentPage
    {
        private string _login;
        private UserRole _role;
        private CollectionView ticketsView;

        public UserTicketListPage(string login, UserRole role)
        {
            _login = login;
            _role = role;
            Title = "Мои обращения";
            BackgroundColor = UserSettingsService.GetBackgroundColor(_login);
            BuildUI();
            LoadTickets();
        }

        private void BuildUI()
        {
            var title = new Label { Text = "❓ МОИ ОБРАЩЕНИЯ", FontSize = 24, FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.Center, TextColor = UserSettingsService.GetTextColor(_login), Margin = new Thickness(0, 20, 0, 10) };
            var btnNew = new Button { Text = "➕ НОВОЕ ОБРАЩЕНИЕ", BackgroundColor = Color.FromArgb("#4CAF50"), TextColor = Colors.White, HeightRequest = 50, CornerRadius = 25, FontAttributes = FontAttributes.Bold, FontSize = 14, Margin = new Thickness(30, 10, 30, 15) };
            btnNew.Clicked += async (s, e) => await Navigation.PushAsync(new TicketChatPage(_login, _login, _role, null));

            ticketsView = new CollectionView
            {
                Margin = new Thickness(15, 5),
                ItemTemplate = new DataTemplate(() =>
                {
                    var subjectLabel = new Label { FontSize = 16, FontAttributes = FontAttributes.Bold, TextColor = UserSettingsService.GetTextColor(_login) };
                    subjectLabel.SetBinding(Label.TextProperty, "Subject");
                    var fromLabel = new Label { FontSize = 13, TextColor = Color.FromArgb("#7F8C8D") };
                    fromLabel.SetBinding(Label.TextProperty, "FromUserName");
                    var dateLabel = new Label { FontSize = 12, TextColor = Color.FromArgb("#95A5A6") };
                    dateLabel.SetBinding(Label.TextProperty, new Binding("CreatedDate", stringFormat: "{0:dd.MM.yyyy HH:mm}"));
                    var statusBorder = new Border { Padding = new Thickness(10, 5), StrokeThickness = 0, StrokeShape = new RoundRectangle { CornerRadius = 10 }, HorizontalOptions = LayoutOptions.Start, Margin = new Thickness(0, 3, 0, 3) };
                    var statusLabel = new Label { FontSize = 12, FontAttributes = FontAttributes.Bold, TextColor = Colors.White };
                    statusBorder.Content = statusLabel;
                    var msgCountLabel = new Label { FontSize = 11, TextColor = Color.FromArgb("#3498DB"), Margin = new Thickness(0, 3, 0, 0) };
                    var btnGoTo = new Button { Text = "ПЕРЕЙТИ К ВОПРОСУ", BackgroundColor = Color.FromArgb("#3498DB"), TextColor = Colors.White, FontSize = 13, FontAttributes = FontAttributes.Bold, HeightRequest = 45, CornerRadius = 22, Margin = new Thickness(0, 5, 0, 5) };
                    statusBorder.BindingContextChanged += (s, e) =>
                    {
                        if (s is Border border && border.BindingContext is Ticket ticket)
                        {
                            switch (ticket.Status)
                            {
                                case TicketStatus.Открыто: statusLabel.Text = "🟡 Ожидайте ответа"; statusBorder.BackgroundColor = Color.FromArgb("#F39C12"); btnGoTo.BackgroundColor = Color.FromArgb("#F39C12"); btnGoTo.Text = "ПЕРЕЙТИ К ВОПРОСУ"; break;
                                case TicketStatus.В_работе: statusLabel.Text = "🟢 Есть ответ!"; statusBorder.BackgroundColor = Color.FromArgb("#3498DB"); btnGoTo.BackgroundColor = Color.FromArgb("#2ECC71"); btnGoTo.Text = "ПЕРЕЙТИ К ВОПРОСУ"; break;
                                case TicketStatus.Закрыто: statusLabel.Text = "✅ Закрыто"; statusBorder.BackgroundColor = Color.FromArgb("#2ECC71"); btnGoTo.Text = "ПРОСМОТРЕТЬ"; btnGoTo.BackgroundColor = Color.FromArgb("#95A5A6"); break;
                                default: statusLabel.Text = "⚪ Архив"; statusBorder.BackgroundColor = Color.FromArgb("#95A5A6"); break;
                            }
                            msgCountLabel.Text = $"📨 {ticket.Messages.Count} сообщений";
                        }
                    };
                    btnGoTo.Clicked += async (s, e) => { if (s is Button btn && btn.BindingContext is Ticket ticket) await Navigation.PushAsync(new TicketChatPage(_login, _login, _role, ticket)); };
                    return new Border
                    {
                        BackgroundColor = UserSettingsService.GetCardColor(_login),
                        Padding = 15,
                        Margin = new Thickness(0, 8),
                        StrokeThickness = 0,
                        StrokeShape = new RoundRectangle { CornerRadius = 12 },
                        Content = new VerticalStackLayout { Spacing = 12, Children = { new VerticalStackLayout { Spacing = 6, Children = { subjectLabel, fromLabel, dateLabel, statusBorder, msgCountLabel } }, btnGoTo } }
                    };
                })
            };

            var backBtn = new Button { Text = "НАЗАД", BackgroundColor = Color.FromArgb("#95A5A6"), TextColor = Colors.White, HeightRequest = 50, CornerRadius = 25, FontAttributes = FontAttributes.Bold, FontSize = 14, Margin = new Thickness(40, 20, 40, 30) };
            backBtn.Clicked += async (s, e) => await Navigation.PopAsync();

            Content = new ScrollView { Content = new VerticalStackLayout { Spacing = 5, Children = { title, btnNew, ticketsView, backBtn } } };
        }

        private async void LoadTickets()
        {
            var tickets = await TicketService.GetUserTickets(_login);
            ticketsView.ItemsSource = tickets;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadTickets();
        }
    }
}