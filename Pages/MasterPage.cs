using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using System;
using System.Linq;
using System.Threading.Tasks;
using Zikr2.Pages;
using Zikr2.Services;
using Zikr2.Models;

namespace Zikr2.Pages
{
    public class MasterPage : BasePage
    {
        private CollectionView requestsView;
        private string currentFilter = "all";
        private bool _isLoading = false;

        // Элементы статистики
        private Label waitingCountLabel;
        private Label workCountLabel;
        private Label doneCountLabel;
        private Label cancelledCountLabel;
        private Label efficiencyLabel;
        private ProgressBar efficiencyProgress;

        // Выпадающий список фильтров
        private Picker filterPicker;

        public MasterPage(string login) : base(login, UserRole.Мастер)
        {
            Title = "Поток исправлений";
            BuildUI();

            Task.Run(async () => {
                await LoadRequests("all");
                await UpdateStats();
            });
        }

        protected override Page CreateNewInstance() => new MasterPage(UserLogin);

        private void BuildUI()
        {
            var mainLayout = new VerticalStackLayout { Spacing = 0 };

            // ========== ХЕДЕР - СИНИЙ ПЕРЕЛИВАЮЩИЙСЯ ГРАДИЕНТ ==========
            var headerGrid = new Grid
            {
                Background = new LinearGradientBrush
                {
                    StartPoint = new Point(0, 0),
                    EndPoint = new Point(1, 1),
                    GradientStops = new GradientStopCollection
                    {
                        new GradientStop { Color = Color.FromArgb("#1A237E"), Offset = 0 },
                        new GradientStop { Color = Color.FromArgb("#0D47A1"), Offset = 0.3f },
                        new GradientStop { Color = Color.FromArgb("#1565C0"), Offset = 0.6f },
                        new GradientStop { Color = Color.FromArgb("#42A5F5"), Offset = 1 }
                    }
                },
                Padding = new Thickness(20, 50, 20, 25),
                RowDefinitions = { new RowDefinition { Height = GridLength.Auto } }
            };

            // Только название программы (без приветствия)
            var titleLabel = new Label
            {
                Text = "ПОТОК ИСПРАВЛЕНИЙ",
                FontSize = 22,
                FontAttributes = FontAttributes.Bold,
                TextColor = Colors.White,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            };
            headerGrid.Add(titleLabel, 0, 0);

            // ========== СТАТИСТИКА (2 строки по 2 карточки) ==========
            var statsGrid = new Grid
            {
                RowSpacing = 10,
                ColumnSpacing = 10,
                Margin = new Thickness(16, 15, 16, 15),
                RowDefinitions = { new RowDefinition { Height = GridLength.Auto }, new RowDefinition { Height = GridLength.Auto } },
                ColumnDefinitions = { new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }, new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) } }
            };

            var waitingCard = CreateStatCard("⏳", "Ожидает", "#FF9800", out waitingCountLabel);
            var workCard = CreateStatCard("🔧", "В работе", "#2196F3", out workCountLabel);
            var doneCard = CreateStatCard("✅", "Выполнено", "#4CAF50", out doneCountLabel);
            var cancelledCard = CreateStatCard("🗑️", "Отменено", "#F44336", out cancelledCountLabel);

            statsGrid.Add(waitingCard, 0, 0);
            statsGrid.Add(workCard, 1, 0);
            statsGrid.Add(doneCard, 0, 1);
            statsGrid.Add(cancelledCard, 1, 1);

            // ========== ВЫПАДАЮЩИЙ СПИСОК ФИЛЬТРОВ ==========
            var filterLabel = new Label
            {
                Text = "📋 ФИЛЬТР ЗАЯВОК:",
                FontSize = 14,
                FontAttributes = FontAttributes.Bold,
                TextColor = Color.FromArgb("#333333"),
                Margin = new Thickness(16, 5, 16, 5)
            };

            filterPicker = new Picker
            {
                Title = "Выберите фильтр",
                BackgroundColor = Colors.White,
                HeightRequest = 48,
                Margin = new Thickness(16, 0, 16, 10),
                FontSize = 14
            };

            filterPicker.Items.Add("📋 Все заявки");
            filterPicker.Items.Add("👤 Мои заявки");
            filterPicker.Items.Add("⏳ В ожидании");
            filterPicker.Items.Add("🔧 В работе");
            filterPicker.Items.Add("✅ Выполнено");
            filterPicker.Items.Add("🗑️ Отменено");
            filterPicker.SelectedIndex = 0;

            filterPicker.SelectedIndexChanged += (s, e) =>
            {
                string selected = filterPicker.SelectedItem?.ToString() ?? "📋 Все заявки";
                currentFilter = selected switch
                {
                    "📋 Все заявки" => "all",
                    "👤 Мои заявки" => "my",
                    "⏳ В ожидании" => "pending",
                    "🔧 В работе" => "work",
                    "✅ Выполнено" => "done",
                    "🗑️ Отменено" => "cancelled",
                    _ => "all"
                };
                LoadRequests(currentFilter);
            };

            // ========== ЭФФЕКТИВНОСТЬ ==========
            var efficiencyCard = new Border
            {
                BackgroundColor = Colors.White,
                Margin = new Thickness(16, 5, 16, 10),
                Padding = new Thickness(16, 12),
                StrokeThickness = 0,
                StrokeShape = new RoundRectangle { CornerRadius = 16 },
                Shadow = new Shadow { Brush = Colors.Black, Opacity = 0.06f, Radius = 8, Offset = new Point(0, 2) }
            };

            var efficiencyGrid = new Grid { ColumnDefinitions = { new ColumnDefinition { Width = GridLength.Star }, new ColumnDefinition { Width = GridLength.Auto } } };

            var efficiencyTitle = new Label { Text = "📊 Эффективность цеха", FontSize = 13, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#0D47A1") };
            efficiencyLabel = new Label { Text = "0%", FontSize = 18, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#2196F3"), HorizontalOptions = LayoutOptions.End };
            efficiencyProgress = new ProgressBar { Progress = 0, HeightRequest = 6, ProgressColor = Color.FromArgb("#2196F3"), BackgroundColor = Color.FromArgb("#E3F2FD"), Margin = new Thickness(0, 6, 0, 0) };

            efficiencyGrid.Add(efficiencyTitle, 0, 0);
            efficiencyGrid.Add(efficiencyLabel, 1, 0);

            var efficiencyStack = new VerticalStackLayout();
            efficiencyStack.Children.Add(efficiencyGrid);
            efficiencyStack.Children.Add(efficiencyProgress);

            efficiencyCard.Content = efficiencyStack;

            // ========== ЗАГОЛОВОК СПИСКА ==========
            var listHeader = new Grid
            {
                Margin = new Thickness(16, 10, 16, 8),
                ColumnDefinitions = { new ColumnDefinition { Width = GridLength.Star }, new ColumnDefinition { Width = GridLength.Auto } }
            };

            var listTitle = new Label { Text = "📋 СПИСОК ЗАЯВОК", FontSize = 13, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#0D47A1") };
            var refreshBtn = new Button { Text = "🔄", BackgroundColor = Colors.Transparent, TextColor = Color.FromArgb("#2196F3"), WidthRequest = 36, HeightRequest = 36, CornerRadius = 18, FontSize = 16 };
            refreshBtn.Clicked += async (s, e) => {
                await LoadRequests(currentFilter);
                await UpdateStats();
            };

            listHeader.Add(listTitle, 0, 0);
            listHeader.Add(refreshBtn, 1, 0);

            // ========== СПИСОК ЗАЯВОК ==========
            requestsView = new CollectionView
            {
                Margin = new Thickness(12, 0, 12, 80),
                HeightRequest = 500,
                ItemTemplate = new DataTemplate(() => CreatePremiumRequestCard())
            };
            requestsView.SelectionChanged += async (s, e) =>
            {
                if (_isLoading) return;
                if (e.CurrentSelection.FirstOrDefault() is WorkRequest req)
                {
                    await Navigation.PushAsync(new RequestDetailsPage(req, UserLogin, true));
                    requestsView.SelectedItem = null;
                }
            };

            mainLayout.Children.Add(headerGrid);
            mainLayout.Children.Add(statsGrid);
            mainLayout.Children.Add(filterLabel);
            mainLayout.Children.Add(filterPicker);
            mainLayout.Children.Add(efficiencyCard);
            mainLayout.Children.Add(listHeader);
            mainLayout.Children.Add(requestsView);

            Content = new ScrollView { Content = mainLayout };
        }

        private Border CreateStatCard(string icon, string label, string color, out Label valueLabel)
        {
            valueLabel = new Label
            {
                Text = "0",
                FontSize = 20,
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
                HeightRequest = 80
            };

            card.Content = new VerticalStackLayout
            {
                Spacing = 2,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center,
                Children = {
                    new Label { Text = icon, FontSize = 20, HorizontalOptions = LayoutOptions.Center },
                    valueLabel,
                    new Label { Text = label, FontSize = 10, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb(color), HorizontalOptions = LayoutOptions.Center }
                }
            };

            return card;
        }

        private Border CreatePremiumRequestCard()
        {
            var mainBorder = new Border
            {
                Margin = new Thickness(0, 8),
                Padding = 0,
                StrokeThickness = 0,
                Shadow = new Shadow { Brush = Colors.Black, Opacity = 0.08f, Radius = 10, Offset = new Point(0, 2) }
            };

            var priorityStrip = new Border
            {
                WidthRequest = 5,
                StrokeThickness = 0,
                StrokeShape = new RoundRectangle { CornerRadius = 2.5f },
                HorizontalOptions = LayoutOptions.Start,
                VerticalOptions = LayoutOptions.Fill
            };

            var contentStack = new VerticalStackLayout { Padding = new Thickness(14, 12), Spacing = 8 };

            var headerRow = new Grid { ColumnDefinitions = { new ColumnDefinition { Width = GridLength.Star }, new ColumnDefinition { Width = GridLength.Auto } } };
            var equipLabel = new Label { FontSize = 15, FontAttributes = FontAttributes.Bold, LineBreakMode = LineBreakMode.TailTruncation };
            equipLabel.SetBinding(Label.TextProperty, "EquipmentName");

            var priorityBadge = new Border { Padding = new Thickness(8, 3), StrokeThickness = 0, StrokeShape = new RoundRectangle { CornerRadius = 10 }, HorizontalOptions = LayoutOptions.End };
            var priorityText = new Label { FontSize = 9, FontAttributes = FontAttributes.Bold, TextColor = Colors.White };
            priorityText.SetBinding(Label.TextProperty, "Priority");
            priorityBadge.Content = priorityText;

            headerRow.Add(equipLabel, 0, 0);
            headerRow.Add(priorityBadge, 1, 0);

            var problemLabel = new Label { FontSize = 12, TextColor = Color.FromArgb("#666666"), MaxLines = 2, LineBreakMode = LineBreakMode.TailTruncation };
            problemLabel.SetBinding(Label.TextProperty, "ProblemDescription");

            var infoRow = new HorizontalStackLayout { Spacing = 12 };
            var locationLabel = new Label { FontSize = 11, FontAttributes = FontAttributes.Bold };
            locationLabel.SetBinding(Label.TextProperty, "Location");
            var dateLabel = new Label { FontSize = 10, TextColor = Color.FromArgb("#999999") };
            dateLabel.SetBinding(Label.TextProperty, new Binding("CreatedDate", stringFormat: "{0:dd.MM.yyyy}"));
            infoRow.Children.Add(locationLabel);
            infoRow.Children.Add(dateLabel);

            var bottomRow = new Grid { ColumnDefinitions = { new ColumnDefinition { Width = GridLength.Auto }, new ColumnDefinition { Width = GridLength.Star } }, ColumnSpacing = 8 };

            var statusBorder = new Border { Padding = new Thickness(10, 4), StrokeThickness = 0, StrokeShape = new RoundRectangle { CornerRadius = 12 }, HorizontalOptions = LayoutOptions.Start };
            var statusLabel = new Label { FontSize = 10, FontAttributes = FontAttributes.Bold, TextColor = Colors.White };
            statusLabel.SetBinding(Label.TextProperty, "Status");
            statusBorder.Content = statusLabel;

            var buttonsRow = new HorizontalStackLayout { Spacing = 8, HorizontalOptions = LayoutOptions.End };
            var btnTake = new Button { Text = "Взять", BackgroundColor = Color.FromArgb("#2196F3"), FontSize = 11, FontAttributes = FontAttributes.Bold, HeightRequest = 30, CornerRadius = 15, WidthRequest = 70 };
            var btnCancel = new Button { Text = "Отмена", BackgroundColor = Color.FromArgb("#F44336"), FontSize = 11, FontAttributes = FontAttributes.Bold, HeightRequest = 30, CornerRadius = 15, WidthRequest = 70 };
            var btnComplete = new Button { Text = "Завершить", BackgroundColor = Color.FromArgb("#4CAF50"), FontSize = 11, FontAttributes = FontAttributes.Bold, HeightRequest = 30, CornerRadius = 15, WidthRequest = 80 };

            bottomRow.Add(statusBorder, 0, 0);
            bottomRow.Add(buttonsRow, 1, 0);

            contentStack.Children.Add(headerRow);
            contentStack.Children.Add(problemLabel);
            contentStack.Children.Add(infoRow);
            contentStack.Children.Add(bottomRow);

            var cardGrid = new Grid { ColumnDefinitions = { new ColumnDefinition { Width = GridLength.Auto }, new ColumnDefinition { Width = GridLength.Star } } };
            cardGrid.Add(priorityStrip, 0, 0);
            cardGrid.Add(new Border { BackgroundColor = Colors.White, StrokeThickness = 0, StrokeShape = new RoundRectangle { CornerRadius = 14 }, Content = contentStack }, 1, 0);

            mainBorder.Content = cardGrid;

            mainBorder.BindingContextChanged += (s, e) =>
            {
                if (s is Border border && border.BindingContext is WorkRequest req)
                {
                    var stripColor = req.Priority switch
                    {
                        PriorityLevel.Высокий => "#F44336",
                        PriorityLevel.Средний => "#FF9800",
                        _ => "#4CAF50"
                    };
                    priorityStrip.BackgroundColor = Color.FromArgb(stripColor);

                    var priorityColor = req.Priority switch
                    {
                        PriorityLevel.Высокий => "#F44336",
                        PriorityLevel.Средний => "#FF9800",
                        _ => "#4CAF50"
                    };
                    priorityBadge.BackgroundColor = Color.FromArgb(priorityColor);

                    var statusColor = req.Status switch
                    {
                        RequestStatus.Ожидание => "#FF9800",
                        RequestStatus.ВРаботе => "#2196F3",
                        RequestStatus.Готово => "#4CAF50",
                        RequestStatus.Отменено => "#F44336",
                        _ => "#999999"
                    };
                    statusBorder.BackgroundColor = Color.FromArgb(statusColor);

                    locationLabel.TextColor = req.Priority == PriorityLevel.Высокий ? Color.FromArgb("#F44336") : Color.FromArgb("#2196F3");

                    btnTake.IsVisible = req.Status == RequestStatus.Ожидание;
                    btnCancel.IsVisible = req.Status == RequestStatus.Ожидание || req.Status == RequestStatus.ВРаботе;
                    btnComplete.IsVisible = req.Status == RequestStatus.ВРаботе;

                    buttonsRow.Children.Clear();
                    if (btnTake.IsVisible) buttonsRow.Children.Add(btnTake);
                    if (btnCancel.IsVisible) buttonsRow.Children.Add(btnCancel);
                    if (btnComplete.IsVisible) buttonsRow.Children.Add(btnComplete);
                }
            };

            btnTake.Clicked += async (s, e) =>
            {
                if (s is Button b && b.BindingContext is WorkRequest req)
                {
                    await DataService.UpdateRequestStatus(req.Id, RequestStatus.ВРаботе, UserLogin);
                    await DisplayAlert("Успех", "✅ Заявка взята в работу", "OK");
                    await LoadRequests(currentFilter);
                    await UpdateStats();
                }
            };

            btnCancel.Clicked += async (s, e) =>
            {
                if (s is Button b && b.BindingContext is WorkRequest req && await DisplayAlert("Отмена", "Отменить заявку?", "Да", "Нет"))
                {
                    await DataService.UpdateRequestStatus(req.Id, RequestStatus.Отменено);
                    await DisplayAlert("Успех", "❌ Заявка отменена", "OK");
                    await LoadRequests(currentFilter);
                    await UpdateStats();
                }
            };

            btnComplete.Clicked += async (s, e) =>
            {
                if (s is Button b && b.BindingContext is WorkRequest req)
                    await Navigation.PushAsync(new RequestDetailsPage(req, UserLogin, true));
            };

            return mainBorder;
        }

        private async Task LoadRequests(string filter)
        {
            _isLoading = true;
            try
            {
                var allRequests = await DataService.GetAllRequests();
                var filteredRequests = filter switch
                {
                    "my" => allRequests.Where(r => r.AssignedTo == UserLogin || r.CreatedBy == UserLogin).ToList(),
                    "pending" => allRequests.Where(r => r.Status == RequestStatus.Ожидание).ToList(),
                    "work" => allRequests.Where(r => r.Status == RequestStatus.ВРаботе).ToList(),
                    "done" => allRequests.Where(r => r.Status == RequestStatus.Готово).ToList(),
                    "cancelled" => allRequests.Where(r => r.Status == RequestStatus.Отменено).ToList(),
                    _ => allRequests.ToList()
                };
                requestsView.ItemsSource = filteredRequests.OrderByDescending(r => r.CreatedDate);
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", ex.Message, "OK");
            }
            finally
            {
                _isLoading = false;
            }
        }

        private async Task UpdateStats()
        {
            try
            {
                var allRequests = await DataService.GetAllRequests();
                waitingCountLabel.Text = allRequests.Count(r => r.Status == RequestStatus.Ожидание).ToString();
                workCountLabel.Text = allRequests.Count(r => r.Status == RequestStatus.ВРаботе).ToString();
                doneCountLabel.Text = allRequests.Count(r => r.Status == RequestStatus.Готово).ToString();
                cancelledCountLabel.Text = allRequests.Count(r => r.Status == RequestStatus.Отменено).ToString();

                var completed = allRequests.Count(r => r.Status == RequestStatus.Готово);
                var total = allRequests.Count(r => r.Status != RequestStatus.Отменено);
                var efficiency = total > 0 ? (double)completed / total : 0;
                efficiencyLabel.Text = $"{(int)(efficiency * 100)}%";
                efficiencyProgress.Progress = efficiency;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка статистики: {ex.Message}");
            }
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadRequests(currentFilter);
            await UpdateStats();
        }
    }
}