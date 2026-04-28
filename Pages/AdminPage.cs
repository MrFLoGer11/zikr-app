using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using System;
using System.Linq;
using System.Threading.Tasks;
using Zikr2.Pages;
using Zikr2.Models;
using Zikr2.Services;

namespace Zikr2.Pages
{
    public class AdminPage : BasePage
    {
        private Label requestsCountLabel;
        private Label usersCountLabel;
        private Label messagesCountLabel;
        private Label ticketsCountLabel;
        private Label efficiencyLabel;
        private ProgressBar efficiencyProgress;
        private CollectionView recentRequestsView;
        private CollectionView topUsersView;

        public AdminPage(string login) : base(login, UserRole.Администратор)
        {
            Title = "Панель администратора";
            BuildUI();
            LoadDashboardData();
        }

        protected override Page CreateNewInstance() => new AdminPage(UserLogin);

        private void BuildUI()
        {
            var scrollView = new ScrollView();
            var mainLayout = new VerticalStackLayout { Spacing = 0 };

            // ХЕДЕР
            var headerGrid = new Grid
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
                Padding = new Thickness(20, 50, 20, 25)
            };

            var titleLabel = new Label
            {
                Text = "ПАНЕЛЬ АДМИНИСТРАТОРА",
                FontSize = 20,
                FontAttributes = FontAttributes.Bold,
                TextColor = Colors.White,
                HorizontalOptions = LayoutOptions.Center
            };
            headerGrid.Add(titleLabel, 0, 0);

            // Статистика - 3 карточки в ряд
            var statsGrid = new Grid
            {
                RowSpacing = 8,
                ColumnSpacing = 8,
                Margin = new Thickness(16, 15, 16, 15),
                ColumnDefinitions = { new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }, new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }, new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) } }
            };

            statsGrid.Add(CreateStatCard("📋", "ЗАЯВКИ", "#2196F3", out requestsCountLabel), 0, 0);
            statsGrid.Add(CreateStatCard("👥", "ПОЛЬЗОВАТЕЛИ", "#4CAF50", out usersCountLabel), 1, 0);
            statsGrid.Add(CreateStatCard("💬", "СООБЩЕНИЯ", "#FF9800", out messagesCountLabel), 2, 0);

            // Вторая строка статистики
            var statsRow2 = new Grid
            {
                RowSpacing = 8,
                ColumnSpacing = 8,
                Margin = new Thickness(16, 0, 16, 15),
                ColumnDefinitions = { new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }, new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) } }
            };

            statsRow2.Add(CreateStatCard("❓", "ОБРАЩЕНИЯ", "#E74C3C", out ticketsCountLabel), 0, 0);
            statsRow2.Add(CreateEfficiencyCard(), 1, 0);

            // Быстрые действия
            var actionsLabel = new Label
            {
                Text = "⚡ БЫСТРЫЕ ДЕЙСТВИЯ",
                FontSize = 14,
                FontAttributes = FontAttributes.Bold,
                TextColor = Color.FromArgb("#1A237E"),
                Margin = new Thickness(16, 10, 16, 8)
            };

            var actionsGrid = new Grid
            {
                RowSpacing = 8,
                ColumnSpacing = 8,
                Margin = new Thickness(16, 0, 16, 15),
                RowDefinitions = { new RowDefinition { Height = GridLength.Auto }, new RowDefinition { Height = GridLength.Auto } },
                ColumnDefinitions = { new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }, new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) } }
            };

            actionsGrid.Add(CreateActionButton("👥 Управление пользователями", "#4CAF50", OnUsersClicked), 0, 0);
            actionsGrid.Add(CreateActionButton("📊 Статистика", "#2196F3", OnStatsClicked), 1, 0);
            actionsGrid.Add(CreateActionButton("📄 Отчеты", "#9C27B0", OnReportsClicked), 0, 1);
            actionsGrid.Add(CreateActionButton("❓ Обращения", "#FF9800", OnTicketsClicked), 1, 1);

            // Последние заявки
            var recentLabel = new Label
            {
                Text = "📋 ПОСЛЕДНИЕ ЗАЯВКИ",
                FontSize = 14,
                FontAttributes = FontAttributes.Bold,
                TextColor = Color.FromArgb("#1A237E"),
                Margin = new Thickness(16, 10, 16, 8)
            };

            recentRequestsView = new CollectionView
            {
                HeightRequest = 200,
                Margin = new Thickness(12, 0, 12, 10),
                ItemTemplate = new DataTemplate(() => CreateRecentRequestCard())
            };

            // ТОП сотрудники
            var topLabel = new Label
            {
                Text = "🏆 ТОП СОТРУДНИКИ",
                FontSize = 14,
                FontAttributes = FontAttributes.Bold,
                TextColor = Color.FromArgb("#1A237E"),
                Margin = new Thickness(16, 10, 16, 8)
            };

            topUsersView = new CollectionView
            {
                HeightRequest = 180,
                Margin = new Thickness(12, 0, 12, 30),
                ItemTemplate = new DataTemplate(() => CreateTopUserCard())
            };

            mainLayout.Children.Add(headerGrid);
            mainLayout.Children.Add(statsGrid);
            mainLayout.Children.Add(statsRow2);
            mainLayout.Children.Add(actionsLabel);
            mainLayout.Children.Add(actionsGrid);
            mainLayout.Children.Add(recentLabel);
            mainLayout.Children.Add(recentRequestsView);
            mainLayout.Children.Add(topLabel);
            mainLayout.Children.Add(topUsersView);

            scrollView.Content = mainLayout;
            Content = scrollView;
        }

        private Border CreateStatCard(string icon, string label, string color, out Label valueLabel)
        {
            valueLabel = new Label
            {
                Text = "0",
                FontSize = 24,
                FontAttributes = FontAttributes.Bold,
                TextColor = Color.FromArgb(color),
                HorizontalOptions = LayoutOptions.Center
            };

            var card = new Border
            {
                BackgroundColor = Color.FromArgb($"{color}12"),
                Padding = 10,
                StrokeThickness = 0,
                StrokeShape = new RoundRectangle { CornerRadius = 14 },
                HeightRequest = 90
            };

            card.Content = new VerticalStackLayout
            {
                Spacing = 4,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center,
                Children = {
                    new Label { Text = icon, FontSize = 24, HorizontalOptions = LayoutOptions.Center },
                    valueLabel,
                    new Label { Text = label, FontSize = 10, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb(color), HorizontalOptions = LayoutOptions.Center }
                }
            };

            return card;
        }

        private Border CreateEfficiencyCard()
        {
            var card = new Border
            {
                BackgroundColor = Color.FromArgb("#4CAF5012"),
                Padding = 10,
                StrokeThickness = 0,
                StrokeShape = new RoundRectangle { CornerRadius = 14 },
                HeightRequest = 90
            };

            efficiencyLabel = new Label
            {
                Text = "0%",
                FontSize = 24,
                FontAttributes = FontAttributes.Bold,
                TextColor = Color.FromArgb("#4CAF50"),
                HorizontalOptions = LayoutOptions.Center
            };

            efficiencyProgress = new ProgressBar
            {
                Progress = 0,
                HeightRequest = 6,
                ProgressColor = Color.FromArgb("#4CAF50"),
                BackgroundColor = Color.FromArgb("#E8F5E9"),
                Margin = new Thickness(10, 5, 10, 0)
            };

            card.Content = new VerticalStackLayout
            {
                Spacing = 2,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center,
                Children = {
                    new Label { Text = "📈", FontSize = 24, HorizontalOptions = LayoutOptions.Center },
                    efficiencyLabel,
                    new Label { Text = "ЭФФЕКТИВНОСТЬ", FontSize = 10, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#4CAF50"), HorizontalOptions = LayoutOptions.Center },
                    efficiencyProgress
                }
            };

            return card;
        }

        private Button CreateActionButton(string text, string color, EventHandler handler)
        {
            var btn = new Button
            {
                Text = text,
                BackgroundColor = Color.FromArgb(color),
                TextColor = Colors.White,
                HeightRequest = 45,
                CornerRadius = 22,
                FontSize = 12,
                FontAttributes = FontAttributes.Bold
            };
            btn.Clicked += handler;
            return btn;
        }

        private Border CreateRecentRequestCard()
        {
            var border = new Border
            {
                Margin = new Thickness(0, 4),
                Padding = 10,
                StrokeThickness = 0,
                StrokeShape = new RoundRectangle { CornerRadius = 10 },
                BackgroundColor = Colors.White,
                Shadow = new Shadow { Brush = Colors.Black, Opacity = 0.05f, Radius = 5, Offset = new Point(0, 2) }
            };

            var equipLabel = new Label { FontSize = 14, FontAttributes = FontAttributes.Bold };
            equipLabel.SetBinding(Label.TextProperty, "EquipmentName");

            var statusLabel = new Label { FontSize = 11 };
            statusLabel.SetBinding(Label.TextProperty, "Status");

            border.Content = new HorizontalStackLayout
            {
                Spacing = 10,
                Children = { equipLabel, statusLabel }
            };

            return border;
        }

        private Border CreateTopUserCard()
        {
            var border = new Border
            {
                Margin = new Thickness(0, 4),
                Padding = 10,
                StrokeThickness = 0,
                StrokeShape = new RoundRectangle { CornerRadius = 10 },
                BackgroundColor = Colors.White,
                Shadow = new Shadow { Brush = Colors.Black, Opacity = 0.05f, Radius = 5, Offset = new Point(0, 2) }
            };

            var nameLabel = new Label { FontSize = 14, FontAttributes = FontAttributes.Bold };
            nameLabel.SetBinding(Label.TextProperty, "FullName");

            var countLabel = new Label { FontSize = 12, TextColor = Color.FromArgb("#2196F3") };
            countLabel.SetBinding(Label.TextProperty, new Binding("BreakdownCount", stringFormat: "✅ {0} заявок"));

            border.Content = new HorizontalStackLayout
            {
                Spacing = 10,
                Children = { nameLabel, countLabel }
            };

            return border;
        }

        private async 
        Task
LoadDashboardData()
        {
            try
            {
                var allRequests = await DataService.GetAllRequests();
                var users = await UserService.GetAllUsers();
                var messages = await MessageService.GetInbox(UserLogin);
                var tickets = await TicketService.GetAllActiveTickets();

                requestsCountLabel.Text = allRequests.Count.ToString();
                usersCountLabel.Text = users.Count(u => u.IsActive).ToString();
                messagesCountLabel.Text = messages.Count(m => !m.IsRead).ToString();
                ticketsCountLabel.Text = tickets.Count(t => t.Status == TicketStatus.Открыто).ToString();

                var completed = allRequests.Count(r => r.Status == RequestStatus.Готово);
                var total = allRequests.Count(r => r.Status != RequestStatus.Отменено);
                var efficiency = total > 0 ? (double)completed / total : 0;
                efficiencyLabel.Text = $"{(int)(efficiency * 100)}%";
                efficiencyProgress.Progress = efficiency;

                var recentRequests = allRequests.OrderByDescending(r => r.CreatedDate).Take(5).ToList();
                recentRequestsView.ItemsSource = recentRequests;

                var topUsers = allRequests
                    .Where(r => r.Status == RequestStatus.Готово && !string.IsNullOrEmpty(r.CreatedBy))
                    .GroupBy(r => r.CreatedBy)
                    .Select(g => new { FullName = g.Key, BreakdownCount = g.Count() })
                    .OrderByDescending(x => x.BreakdownCount)
                    .Take(5)
                    .ToList();
                topUsersView.ItemsSource = topUsers;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", ex.Message, "OK");
            }
        }

        private async void OnUsersClicked(object? sender, EventArgs e)
        {
            await Navigation.PushAsync(new UserManagementPage());
        }

        private async void OnStatsClicked(object? sender, EventArgs e)
        {
            await Navigation.PushAsync(new StatisticsPage(UserLogin));
        }

        private async void OnReportsClicked(object? sender, EventArgs e)
        {
            await Navigation.PushAsync(new ReportsPage(UserLogin, true));
        }

        private async void OnTicketsClicked(object? sender, EventArgs e)
        {
            await Navigation.PushAsync(new AdminTicketPage());
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadDashboardData();
        }
    }
}