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
    public class StatisticsPage : ContentPage
    {
        private string _login;
        private CollectionView requestsView;
        private Label waitingCountLabel;
        private Label workCountLabel;
        private Label doneCountLabel;
        private Label totalCountLabel;
        private Label deletedCountLabel;
        private Picker filterPicker;
        private Picker typePicker;
        private bool _isAdmin;

        public StatisticsPage(string login = "")
        {
            _login = login;
            _isAdmin = (login == "admin" || login == "Администратор");
            Title = "Статистика";
            BackgroundColor = Color.FromArgb("#E8F5E9");
            BuildUI();
            LoadStatistics();
        }

        private void BuildUI()
        {
            var headerBorder = new Border
            {
                BackgroundColor = Color.FromArgb("#2E7D32"),
                Padding = new Thickness(20, 25),
                StrokeThickness = 0,
                StrokeShape = new RoundRectangle { CornerRadius = 0 },
                Content = new Label { Text = "📊 СТАТИСТИКА РАБОТЫ", FontSize = 22, FontAttributes = FontAttributes.Bold, TextColor = Colors.White, HorizontalOptions = LayoutOptions.Center }
            };

            var statsGrid = new Grid
            {
                RowSpacing = 8,
                ColumnSpacing = 8,
                Margin = new Thickness(15, 8, 15, 15),
                RowDefinitions = { new RowDefinition { Height = GridLength.Auto }, new RowDefinition { Height = GridLength.Auto }, new RowDefinition { Height = GridLength.Auto } },
                ColumnDefinitions = { new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }, new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) } }
            };
            var waitingCard = CreateStatCard("⏳ ОЖИДАНИЕ", "#FF9800", out waitingCountLabel);
            var workCard = CreateStatCard("🔧 РАБОТА", "#4CAF50", out workCountLabel);
            var doneCard = CreateStatCard("✅ ГОТОВО", "#2E7D32", out doneCountLabel);
            var totalCard = CreateStatCard("📋 ВСЕГО", "#2196F3", out totalCountLabel);
            var deletedCard = CreateStatCard("🗑 УДАЛЕНО", "#D32F2F", out deletedCountLabel);
            statsGrid.Children.Add(waitingCard); Grid.SetRow(waitingCard, 0); Grid.SetColumn(waitingCard, 0);
            statsGrid.Children.Add(workCard); Grid.SetRow(workCard, 0); Grid.SetColumn(workCard, 1);
            statsGrid.Children.Add(doneCard); Grid.SetRow(doneCard, 1); Grid.SetColumn(doneCard, 0);
            statsGrid.Children.Add(totalCard); Grid.SetRow(totalCard, 1); Grid.SetColumn(totalCard, 1);
            statsGrid.Children.Add(deletedCard); Grid.SetRow(deletedCard, 2); Grid.SetColumn(deletedCard, 0); Grid.SetColumnSpan(deletedCard, 2);

            typePicker = new Picker { Title = "Выберите тип", BackgroundColor = Colors.White, HeightRequest = 45, Margin = new Thickness(20, 0, 20, 5), FontSize = 14 };
            typePicker.Items.Add("📋 АКТИВНЫЕ ЗАЯВКИ");
            typePicker.Items.Add("🗑 УДАЛЕННЫЕ ЗАЯВКИ");
            typePicker.SelectedIndex = 0;
            typePicker.SelectedIndexChanged += OnTypeChanged;

            filterPicker = new Picker { Title = "Выберите статус", BackgroundColor = Colors.White, HeightRequest = 45, Margin = new Thickness(20, 0, 20, 10), FontSize = 14, IsVisible = true };
            filterPicker.Items.Add("📋 ВСЕ ЗАЯВКИ");
            filterPicker.Items.Add("⏳ В ОЖИДАНИИ");
            filterPicker.Items.Add("🔧 В РАБОТЕ");
            filterPicker.Items.Add("✅ ВЫПОЛНЕНО");
            filterPicker.SelectedIndex = 0;
            filterPicker.SelectedIndexChanged += OnFilterChanged;

            requestsView = new CollectionView
            {
                Margin = new Thickness(15, 0, 15, 0),
                HeightRequest = 350,
                ItemTemplate = new DataTemplate(() => CreateRequestCard())
            };
            requestsView.SelectionChanged += async (s, e) =>
            {
                if (e.CurrentSelection.FirstOrDefault() is WorkRequest request)
                    await ShowRequestDetails(request);
                requestsView.SelectedItem = null;
            };

            var refreshBtn = new Button { Text = "🔄 ОБНОВИТЬ", BackgroundColor = Color.FromArgb("#4CAF50"), TextColor = Colors.White, HeightRequest = 45, CornerRadius = 22, FontAttributes = FontAttributes.Bold, FontSize = 13 };
            refreshBtn.Clicked += async (s, e) => await LoadStatistics();
            var backBtn = new Button { Text = "◀ НАЗАД", BackgroundColor = Color.FromArgb("#95A5A6"), TextColor = Colors.White, HeightRequest = 45, CornerRadius = 22, FontAttributes = FontAttributes.Bold, FontSize = 13 };
            backBtn.Clicked += async (s, e) => await Navigation.PopAsync();
            var buttonsGrid = new Grid { ColumnSpacing = 10, Margin = new Thickness(20, 15, 20, 20), ColumnDefinitions = { new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }, new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) } } };
            buttonsGrid.Children.Add(refreshBtn); Grid.SetColumn(refreshBtn, 0);
            buttonsGrid.Children.Add(backBtn); Grid.SetColumn(backBtn, 1);

            var mainLayout = new VerticalStackLayout();
            mainLayout.Children.Add(headerBorder);
            mainLayout.Children.Add(statsGrid);
            mainLayout.Children.Add(new Label { Text = "📂 ТИП ПРОСМОТРА", FontSize = 14, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#1B5E20"), Margin = new Thickness(20, 5, 20, 5) });
            mainLayout.Children.Add(typePicker);
            if (_isAdmin) mainLayout.Children.Add(new Label { Text = "🎯 ФИЛЬТР ПО СТАТУСУ", FontSize = 14, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#1B5E20"), Margin = new Thickness(20, 10, 20, 5) });
            if (_isAdmin) mainLayout.Children.Add(filterPicker);
            mainLayout.Children.Add(requestsView);
            mainLayout.Children.Add(buttonsGrid);

            Content = new ScrollView { Content = mainLayout };
        }

        private Border CreateStatCard(string title, string color, out Label countLabel)
        {
            countLabel = new Label { Text = "0", FontSize = 22, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb(color), HorizontalOptions = LayoutOptions.Center };
            return new Border
            {
                BackgroundColor = Colors.White,
                Padding = 8,
                StrokeThickness = 0,
                StrokeShape = new RoundRectangle { CornerRadius = 12 },
                Content = new VerticalStackLayout { Spacing = 2, HorizontalOptions = LayoutOptions.Center, Children = { new Label { Text = title.Split(' ')[0], FontSize = 18, HorizontalOptions = LayoutOptions.Center }, new Label { Text = title, FontSize = 10, TextColor = Color.FromArgb(color), FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.Center }, countLabel } }
            };
        }

        private Border CreateRequestCard()
        {
            var equipmentLabel = new Label { FontSize = 15, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#1B5E20") };
            equipmentLabel.SetBinding(Label.TextProperty, "EquipmentName");
            var problemLabel = new Label { FontSize = 12, TextColor = Color.FromArgb("#7F8C8D"), MaxLines = 2 };
            problemLabel.SetBinding(Label.TextProperty, "ProblemDescription");
            var locationLabel = new Label { FontSize = 11, TextColor = Color.FromArgb("#4CAF50") };
            locationLabel.SetBinding(Label.TextProperty, "Location");
            var statusLabel = new Label { FontSize = 11, FontAttributes = FontAttributes.Bold, TextColor = Colors.White, Padding = new Thickness(6, 3) };
            statusLabel.SetBinding(Label.TextProperty, "Status");
            var deleteBtn = new Button { Text = "🗑 УДАЛИТЬ", BackgroundColor = Color.FromArgb("#D32F2F"), TextColor = Colors.White, FontSize = 11, HeightRequest = 30, CornerRadius = 15, WidthRequest = 80, IsVisible = _isAdmin };
            var restoreBtn = new Button { Text = "↩️ ВОССТАНОВИТЬ", BackgroundColor = Color.FromArgb("#4CAF50"), TextColor = Colors.White, FontSize = 11, HeightRequest = 30, CornerRadius = 15, WidthRequest = 100, IsVisible = false };
            var permanentDeleteBtn = new Button { Text = "🗑 УДАЛИТЬ НАВСЕГДА", BackgroundColor = Color.FromArgb("#D32F2F"), TextColor = Colors.White, FontSize = 11, HeightRequest = 30, CornerRadius = 15, WidthRequest = 120, IsVisible = false };
            statusLabel.BindingContextChanged += (s, e) => { if (s is Label label && label.BindingContext is WorkRequest request) statusLabel.BackgroundColor = request.Status switch { RequestStatus.Ожидание => Color.FromArgb("#FF9800"), RequestStatus.ВРаботе => Color.FromArgb("#4CAF50"), RequestStatus.Готово => Color.FromArgb("#2E7D32"), RequestStatus.Отменено => Color.FromArgb("#D32F2F"), _ => Colors.Gray }; };
            deleteBtn.Clicked += async (s, e) => { if (s is Button btn && btn.BindingContext is WorkRequest req && await DisplayAlert("Удаление", $"Удалить заявку #{req.Id}?", "Да", "Нет")) { await DataService.MoveToDeleted(req.Id); await LoadStatistics(); await DisplayAlert("Успех", "Заявка перемещена в архив", "OK"); } };
            restoreBtn.Clicked += async (s, e) => { if (s is Button btn && btn.BindingContext is WorkRequest req) { await DataService.RestoreRequest(req.Id); await LoadStatistics(); await DisplayAlert("Успех", "Заявка восстановлена", "OK"); } };
            permanentDeleteBtn.Clicked += async (s, e) => { if (s is Button btn && btn.BindingContext is WorkRequest req && await DisplayAlert("Окончательное удаление", $"Удалить заявку #{req.Id} навсегда? Это действие нельзя отменить!", "Да", "Нет")) { await DataService.PermanentDeleteRequest(req.Id); await LoadStatistics(); await DisplayAlert("Успех", "Заявка удалена навсегда", "OK"); } };
            return new Border
            {
                BackgroundColor = Colors.White,
                Padding = 3,
                Margin = new Thickness(0, 4),
                StrokeThickness = 0,
                StrokeShape = new RoundRectangle { CornerRadius = 8 },
                Content = new StackLayout { Padding = 10, Spacing = 4, Children = { new Grid { ColumnDefinitions = { new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }, new ColumnDefinition { Width = GridLength.Auto } }, Children = { equipmentLabel, statusLabel } }, problemLabel, locationLabel, new HorizontalStackLayout { Spacing = 8, Margin = new Thickness(0, 5, 0, 0), Children = { deleteBtn, restoreBtn, permanentDeleteBtn } } } }
            };
        }

        private void OnTypeChanged(object? sender, EventArgs e)
        {
            if (typePicker.SelectedIndex == 1) { filterPicker.IsVisible = false; LoadDeletedRequests(); }
            else { filterPicker.IsVisible = _isAdmin; LoadStatistics(); }
        }
        private void OnFilterChanged(object? sender, EventArgs e)
        {
            switch (filterPicker.SelectedIndex)
            {
                case 0: LoadActiveRequests(null); break;
                case 1: LoadActiveRequests(RequestStatus.Ожидание); break;
                case 2: LoadActiveRequests(RequestStatus.ВРаботе); break;
                case 3: LoadActiveRequests(RequestStatus.Готово); break;
            }
        }
        private async Task ShowRequestDetails(WorkRequest request) => await DisplayAlert("📊 Заявка", $"📋 {request.Status}\n\n🔧 {request.EquipmentName}\n📝 {request.ProblemDescription}\n\n📍 {request.Location}\n📅 {request.CreatedDate:dd.MM.yyyy HH:mm}", "OK");
        private async Task LoadStatistics()
        {
            try
            {
                var requests = await DataService.GetAllRequests();
                var deleted = await DataService.GetDeletedRequests();
                waitingCountLabel.Text = requests.Count(r => r.Status == RequestStatus.Ожидание).ToString();
                workCountLabel.Text = requests.Count(r => r.Status == RequestStatus.ВРаботе).ToString();
                doneCountLabel.Text = requests.Count(r => r.Status == RequestStatus.Готово).ToString();
                totalCountLabel.Text = requests.Count.ToString();
                deletedCountLabel.Text = deleted.Count.ToString();
                LoadActiveRequests(null);
            }
            catch (Exception ex) { await DisplayAlert("Ошибка", ex.Message, "OK"); }
        }
        private async Task LoadActiveRequests(RequestStatus? status)
        {
            try
            {
                var allRequests = await DataService.GetAllRequests();
                var filtered = status.HasValue ? allRequests.Where(r => r.Status == status.Value).ToList() : allRequests;
                requestsView.ItemsSource = filtered.OrderByDescending(r => r.CreatedDate);
            }
            catch (Exception ex) { await DisplayAlert("Ошибка", ex.Message, "OK"); }
        }
        private async Task LoadDeletedRequests()
        {
            try
            {
                var deleted = await DataService.GetDeletedRequests();
                requestsView.ItemsSource = deleted.OrderByDescending(r => r.CompletionDate);
            }
            catch (Exception ex) { await DisplayAlert("Ошибка", ex.Message, "OK"); }
        }
    }
}