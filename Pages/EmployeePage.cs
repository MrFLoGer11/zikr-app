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
    public class EmployeePage : BasePage
    {
        private CollectionView requestsView;
        private Label waitingCountLabel;
        private Label workCountLabel;
        private Label doneCountLabel;

        public EmployeePage(string login) : base(login, UserRole.Слесарь)
        {
            Title = "Сотрудник КИПиА";
            BuildUI();
            LoadRequests();
        }

        protected override Page CreateNewInstance() => new EmployeePage(UserLogin);

        private void BuildUI()
        {
            var mainLayout = new VerticalStackLayout { Spacing = 0 };

            // ========== ХЕДЕР С ГРАДИЕНТОМ ==========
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
                Text = "ПОТОК ИСПРАВЛЕНИЙ",
                FontSize = 20,
                FontAttributes = FontAttributes.Bold,
                TextColor = Colors.White,
                HorizontalOptions = LayoutOptions.Center
            };
            headerGrid.Add(titleLabel, 0, 0);

            // ========== СТАТИСТИКА СОТРУДНИКА ==========
            var statsGrid = new Grid
            {
                RowSpacing = 10,
                ColumnSpacing = 10,
                Margin = new Thickness(16, 15, 16, 15),
                ColumnDefinitions = { new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }, new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }, new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) } }
            };

            statsGrid.Add(CreateStatCard("⏳", "В РАБОТЕ", "#FF9800", out workCountLabel), 0, 0);
            statsGrid.Add(CreateStatCard("✅", "ВЫПОЛНЕНО", "#4CAF50", out doneCountLabel), 1, 0);
            statsGrid.Add(CreateActionCard(), 2, 0);

            // ========== КНОПКА НОВОЙ ЗАЯВКИ ==========
            var newRequestBtn = new Button
            {
                Text = "➕ НОВАЯ ЗАЯВКА",
                BackgroundColor = Color.FromArgb("#2196F3"),
                TextColor = Colors.White,
                HeightRequest = 50,
                CornerRadius = 25,
                FontSize = 14,
                FontAttributes = FontAttributes.Bold,
                Margin = new Thickness(16, 5, 16, 15)
            };
            newRequestBtn.Clicked += async (s, e) => await Navigation.PushAsync(new CreateRequestPage(UserLogin));

            // ========== ЗАГОЛОВОК СПИСКА ==========
            var listHeader = new Label
            {
                Text = "📋 МОИ ЗАЯВКИ",
                FontSize = 14,
                FontAttributes = FontAttributes.Bold,
                TextColor = Color.FromArgb("#1A237E"),
                Margin = new Thickness(16, 10, 16, 8)
            };

            // ========== СПИСОК ЗАЯВОК ==========
            requestsView = new CollectionView
            {
                Margin = new Thickness(12, 0, 12, 80),
                HeightRequest = 450,
                ItemTemplate = new DataTemplate(() => CreateRequestCard())
            };
            requestsView.SelectionChanged += async (s, e) =>
            {
                if (e.CurrentSelection.FirstOrDefault() is WorkRequest req)
                {
                    await Navigation.PushAsync(new RequestDetailsPage(req, UserLogin, false));
                    requestsView.SelectedItem = null;
                }
            };

            mainLayout.Children.Add(headerGrid);
            mainLayout.Children.Add(statsGrid);
            mainLayout.Children.Add(newRequestBtn);
            mainLayout.Children.Add(listHeader);
            mainLayout.Children.Add(requestsView);

            Content = new ScrollView { Content = mainLayout };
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

        private Border CreateActionCard()
        {
            waitingCountLabel = new Label
            {
                Text = "0",
                FontSize = 24,
                FontAttributes = FontAttributes.Bold,
                TextColor = Color.FromArgb("#2196F3"),
                HorizontalOptions = LayoutOptions.Center
            };

            var card = new Border
            {
                BackgroundColor = Color.FromArgb("#2196F312"),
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
                    new Label { Text = "📋", FontSize = 24, HorizontalOptions = LayoutOptions.Center },
                    waitingCountLabel,
                    new Label { Text = "ОЖИДАЕТ", FontSize = 10, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#2196F3"), HorizontalOptions = LayoutOptions.Center }
                }
            };

            return card;
        }

        private Border CreateRequestCard()
        {
            var border = new Border
            {
                Margin = new Thickness(0, 8),
                Padding = 12,
                StrokeThickness = 0,
                StrokeShape = new RoundRectangle { CornerRadius = 14 },
                BackgroundColor = Colors.White,
                Shadow = new Shadow { Brush = Colors.Black, Opacity = 0.08f, Radius = 10, Offset = new Point(0, 2) }
            };

            var equipLabel = new Label { FontSize = 15, FontAttributes = FontAttributes.Bold };
            equipLabel.SetBinding(Label.TextProperty, "EquipmentName");

            var problemLabel = new Label { FontSize = 12, TextColor = Color.FromArgb("#666666"), MaxLines = 2 };
            problemLabel.SetBinding(Label.TextProperty, "ProblemDescription");

            var statusLabel = new Label { FontSize = 11, FontAttributes = FontAttributes.Bold };
            statusLabel.SetBinding(Label.TextProperty, "Status");

            // Цвет статуса
            statusLabel.BindingContextChanged += (s, e) =>
            {
                if (s is Label label && label.BindingContext is WorkRequest req)
                {
                    label.TextColor = req.Status switch
                    {
                        RequestStatus.Ожидание => Color.FromArgb("#FF9800"),
                        RequestStatus.ВРаботе => Color.FromArgb("#2196F3"),
                        RequestStatus.Готово => Color.FromArgb("#4CAF50"),
                        RequestStatus.Отменено => Color.FromArgb("#F44336"),
                        _ => Color.FromArgb("#999999")
                    };
                }
            };

            border.Content = new VerticalStackLayout
            {
                Spacing = 8,
                Children = { equipLabel, problemLabel, statusLabel }
            };

            return border;
        }

        private async void LoadRequests()
        {
            var requests = await DataService.GetRequestsByUser(UserLogin);
            requestsView.ItemsSource = requests.OrderByDescending(r => r.CreatedDate);

            workCountLabel.Text = requests.Count(r => r.Status == RequestStatus.ВРаботе).ToString();
            doneCountLabel.Text = requests.Count(r => r.Status == RequestStatus.Готово).ToString();
            waitingCountLabel.Text = requests.Count(r => r.Status == RequestStatus.Ожидание).ToString();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadRequests();
        }
    }
}