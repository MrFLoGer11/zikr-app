using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using System;
using System.Linq;
using System.Threading.Tasks;
using Zikr2.Models;
using Zikr2.Services;

namespace Zikr2.Pages
{
    public class AdminTicketPage : ContentPage
    {
        private CollectionView ticketsView;
        private Label countLabel;

        public AdminTicketPage()
        {
            Title = "Обращения сотрудников";
            BackgroundColor = Color.FromArgb("#F5F5F5");
            BuildUI();
            LoadTickets();
        }

        private void BuildUI()
        {
            var mainLayout = new VerticalStackLayout { Spacing = 0 };

            // Хедер с градиентом
            var headerBorder = new Border
            {
                Background = new LinearGradientBrush
                {
                    StartPoint = new Point(0, 0),
                    EndPoint = new Point(1, 1),
                    GradientStops = new GradientStopCollection
                    {
                        new GradientStop { Color = Color.FromArgb("#1A237E"), Offset = 0 },
                        new GradientStop { Color = Color.FromArgb("#0D47A1"), Offset = 0.5f },
                        new GradientStop { Color = Color.FromArgb("#1565C0"), Offset = 1 }
                    }
                },
                Padding = new Thickness(20, 50, 20, 25),
                StrokeThickness = 0,
                StrokeShape = new RoundRectangle { CornerRadius = 0 }
            };

            var headerTitle = new Label
            {
                Text = "ОБРАЩЕНИЯ СОТРУДНИКОВ",
                FontSize = 18,
                FontAttributes = FontAttributes.Bold,
                TextColor = Colors.White,
                HorizontalOptions = LayoutOptions.Center
            };

            countLabel = new Label
            {
                Text = "",
                FontSize = 12,
                TextColor = Color.FromArgb("#B3E5FC"),
                HorizontalOptions = LayoutOptions.Center,
                Margin = new Thickness(0, 5, 0, 0)
            };

            headerBorder.Content = new VerticalStackLayout { Children = { headerTitle, countLabel } };
            mainLayout.Children.Add(headerBorder);

            // Кнопка обновления
            var btnRefresh = new Button
            {
                Text = "ОБНОВИТЬ",
                BackgroundColor = Color.FromArgb("#2196F3"),
                TextColor = Colors.White,
                HeightRequest = 45,
                CornerRadius = 22,
                FontSize = 13,
                FontAttributes = FontAttributes.Bold,
                Margin = new Thickness(20, 15, 20, 10)
            };
            btnRefresh.Clicked += (s, e) => LoadTickets();
            mainLayout.Children.Add(btnRefresh);

            // Список обращений
            ticketsView = new CollectionView
            {
                Margin = new Thickness(15, 5, 15, 10),
                ItemTemplate = new DataTemplate(() => CreateTicketCard())
            };
            mainLayout.Children.Add(ticketsView);

            // Кнопка назад
            var backBtn = new Button
            {
                Text = "НАЗАД В ГЛАВНОЕ МЕНЮ",
                BackgroundColor = Color.FromArgb("#607D8B"),
                TextColor = Colors.White,
                HeightRequest = 50,
                CornerRadius = 25,
                FontAttributes = FontAttributes.Bold,
                FontSize = 14,
                Margin = new Thickness(30, 15, 30, 30)
            };
            backBtn.Clicked += async (s, e) => await Navigation.PopAsync();
            mainLayout.Children.Add(backBtn);

            Content = new ScrollView { Content = mainLayout };
        }

        private Border CreateTicketCard()
        {
            var card = new Border
            {
                BackgroundColor = Colors.White,
                Padding = new Thickness(15, 12),
                Margin = new Thickness(0, 8),
                StrokeThickness = 0,
                StrokeShape = new RoundRectangle { CornerRadius = 14 },
                Shadow = new Shadow { Brush = Colors.Black, Opacity = 0.06f, Radius = 8, Offset = new Point(0, 2) }
            };

            var mainStack = new VerticalStackLayout { Spacing = 10 };

            // Верхняя строка: тема и статус
            var topRow = new Grid { ColumnDefinitions = { new ColumnDefinition { Width = GridLength.Star }, new ColumnDefinition { Width = GridLength.Auto } }, ColumnSpacing = 8 };

            var subjectLabel = new Label { FontSize = 15, FontAttributes = FontAttributes.Bold, LineBreakMode = LineBreakMode.TailTruncation };
            subjectLabel.SetBinding(Label.TextProperty, "Subject");

            var statusBorder = new Border { Padding = new Thickness(10, 4), StrokeThickness = 0, StrokeShape = new RoundRectangle { CornerRadius = 12 }, BackgroundColor = Color.FromArgb("#FF9800") };
            var statusLabel = new Label { FontSize = 10, FontAttributes = FontAttributes.Bold, TextColor = Colors.White, HorizontalOptions = LayoutOptions.Center };
            statusLabel.SetBinding(Label.TextProperty, "Status");
            statusBorder.Content = statusLabel;

            topRow.Add(subjectLabel, 0, 0);
            topRow.Add(statusBorder, 1, 0);
            mainStack.Children.Add(topRow);

            // Информация об авторе
            var fromLabel = new Label { FontSize = 12, TextColor = Color.FromArgb("#666666") };
            fromLabel.SetBinding(Label.TextProperty, "FromUserName");
            mainStack.Children.Add(fromLabel);

            // Дата
            var dateLabel = new Label { FontSize = 11, TextColor = Color.FromArgb("#999999") };
            dateLabel.SetBinding(Label.TextProperty, new Binding("CreatedDate", stringFormat: "{0:dd.MM.yyyy HH:mm}"));
            mainStack.Children.Add(dateLabel);

            // Количество сообщений
            var msgCountLabel = new Label { FontSize = 11, TextColor = Color.FromArgb("#2196F3"), FontAttributes = FontAttributes.Bold };
            msgCountLabel.SetBinding(Label.TextProperty, "Messages.Count");
            mainStack.Children.Add(msgCountLabel);

            // Кнопки
            var buttonsRow = new Grid { ColumnDefinitions = { new ColumnDefinition { Width = GridLength.Star }, new ColumnDefinition { Width = GridLength.Star } }, ColumnSpacing = 10, Margin = new Thickness(0, 5, 0, 0) };

            var btnReply = new Button { Text = "ОТВЕТИТЬ", BackgroundColor = Color.FromArgb("#4CAF50"), TextColor = Colors.White, FontSize = 12, FontAttributes = FontAttributes.Bold, HeightRequest = 40, CornerRadius = 20 };
            var btnDelete = new Button { Text = "УДАЛИТЬ", BackgroundColor = Color.FromArgb("#F44336"), TextColor = Colors.White, FontSize = 12, FontAttributes = FontAttributes.Bold, HeightRequest = 40, CornerRadius = 20 };

            buttonsRow.Add(btnReply, 0, 0);
            buttonsRow.Add(btnDelete, 1, 0);

            mainStack.Children.Add(buttonsRow);

            card.Content = mainStack;

            // Обновление цвета статуса
            statusBorder.BindingContextChanged += (s, e) =>
            {
                if (s is Border border && border.BindingContext is Ticket ticket)
                {
                    if (ticket.Status == TicketStatus.Открыто)
                    {
                        border.BackgroundColor = Color.FromArgb("#FF9800");
                        ((Label)border.Content).Text = "ОТКРЫТО";
                    }
                    else if (ticket.Status == TicketStatus.В_работе)
                    {
                        border.BackgroundColor = Color.FromArgb("#2196F3");
                        ((Label)border.Content).Text = "В РАБОТЕ";
                    }
                    else if (ticket.Status == TicketStatus.Закрыто)
                    {
                        border.BackgroundColor = Color.FromArgb("#4CAF50");
                        ((Label)border.Content).Text = "ЗАКРЫТО";
                    }

                    // Форматирование количества сообщений
                    ((Label)msgCountLabel).Text = $"Сообщений: {ticket.Messages.Count}";
                }
            };

            // Обработчики кнопок
            btnReply.Clicked += async (s, e) =>
            {
                if (s is Button btn && btn.BindingContext is Ticket ticket)
                    await Navigation.PushAsync(new TicketChatPage("admin", "Администратор", UserRole.Администратор, ticket));
            };

            btnDelete.Clicked += async (s, e) =>
            {
                if (s is Button btn && btn.BindingContext is Ticket ticket && await DisplayAlert("Удаление", $"Удалить обращение от {ticket.FromUserName}?", "Да", "Нет"))
                {
                    await TicketService.DeleteTicketByAdmin(ticket.Id);
                    await DisplayAlert("Успех", "Обращение удалено", "OK");
                    LoadTickets();
                }
            };

            return card;
        }

        private async void LoadTickets()
        {
            try
            {
                var tickets = await TicketService.GetAllActiveTickets();
                ticketsView.ItemsSource = tickets;
                int openCount = tickets.Count(t => t.Status == TicketStatus.Открыто);
                int workingCount = tickets.Count(t => t.Status == TicketStatus.В_работе);

                if (openCount > 0)
                    countLabel.Text = $"Новых: {openCount} | В работе: {workingCount}";
                else
                    countLabel.Text = $"Активных: {workingCount}";
            }
            catch (Exception)
            {
                countLabel.Text = "Ошибка загрузки";
            }
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadTickets();
        }
    }
}