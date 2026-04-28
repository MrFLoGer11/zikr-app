using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Zikr2.Services;
using Zikr2.Models;
using Zikr2.Services;

namespace Zikr2.Pages
{
    public class ReportsPage : ContentPage
    {
        private string _login;
        private DatePicker startDatePicker;
        private DatePicker endDatePicker;
        private Picker periodPicker;
        private Picker formatPicker;

        public ReportsPage(string login, bool isAdmin = false)
        {
            _login = login;
            Title = "Отчеты";
            BackgroundColor = UserSettingsService.GetBackgroundColor(_login);
            BuildUI();
        }

        private void BuildUI()
        {
            var title = new Label
            {
                Text = "📊 ФОРМИРОВАНИЕ ОТЧЕТОВ",
                FontSize = 24,
                FontAttributes = FontAttributes.Bold,
                HorizontalOptions = LayoutOptions.Center,
                TextColor = UserSettingsService.GetTextColor(_login),
                Margin = new Thickness(0, 30, 0, 10)
            };

            periodPicker = new Picker { Title = "Период", BackgroundColor = Colors.White, Margin = new Thickness(20, 0, 20, 10) };
            periodPicker.Items.Add("За неделю");
            periodPicker.Items.Add("За месяц");
            periodPicker.Items.Add("За год");
            periodPicker.Items.Add("Произвольный");
            periodPicker.SelectedIndex = 1;
            periodPicker.SelectedIndexChanged += OnPeriodChanged;

            var periodGrid = new Grid { ColumnSpacing = 10, Margin = new Thickness(20, 0), IsVisible = false };
            periodGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            periodGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            startDatePicker = new DatePicker { Date = DateTime.Now.AddMonths(-1), BackgroundColor = Colors.White };
            endDatePicker = new DatePicker { Date = DateTime.Now, BackgroundColor = Colors.White };
            periodGrid.Children.Add(new StackLayout { Children = { new Label { Text = "С:", FontSize = 12, TextColor = Color.FromArgb("#7F8C8D") }, startDatePicker } }); Grid.SetColumn(startDatePicker, 0);
            periodGrid.Children.Add(new StackLayout { Children = { new Label { Text = "По:", FontSize = 12, TextColor = Color.FromArgb("#7F8C8D") }, endDatePicker } }); Grid.SetColumn(endDatePicker, 1);

            formatPicker = new Picker { Title = "Формат файла", BackgroundColor = Colors.White, Margin = new Thickness(20, 0, 20, 10) };
            formatPicker.Items.Add("PDF формат");
            formatPicker.Items.Add("DOCX формат (Word)");
            formatPicker.SelectedIndex = 0;

            var btnGenerate = new Button { Text = "📄 Сформировать отчет", BackgroundColor = Color.FromArgb("#3498DB"), TextColor = Colors.White, HeightRequest = 60, CornerRadius = 15, FontSize = 14, FontAttributes = FontAttributes.Bold, Margin = new Thickness(20, 10) };
            btnGenerate.Clicked += async (s, e) => await GenerateReport();

            var backBtn = new Button { Text = "НАЗАД", BackgroundColor = Color.FromArgb("#95A5A6"), TextColor = Colors.White, HeightRequest = 50, CornerRadius = 25, FontAttributes = FontAttributes.Bold, Margin = new Thickness(40, 10, 40, 30) };
            backBtn.Clicked += async (s, e) => await Navigation.PopAsync();

            Content = new ScrollView
            {
                Content = new VerticalStackLayout
                {
                    Children = { title, new Label { Text = "📅 Выберите период:", FontSize = 16, FontAttributes = FontAttributes.Bold, TextColor = UserSettingsService.GetTextColor(_login), Margin = new Thickness(20, 10, 20, 5) }, periodPicker, periodGrid, new Label { Text = "📄 Выберите формат:", FontSize = 16, FontAttributes = FontAttributes.Bold, TextColor = UserSettingsService.GetTextColor(_login), Margin = new Thickness(20, 15, 20, 5) }, formatPicker, btnGenerate, backBtn }
                }
            };
        }

        private void OnPeriodChanged(object? sender, EventArgs e)
        {
            var periodGrid = ((Content as ScrollView)?.Content as VerticalStackLayout)?.Children[3] as Grid;
            if (periodGrid != null) periodGrid.IsVisible = periodPicker.SelectedIndex == 3;
        }

        private (DateTime start, DateTime end) GetDateRange()
        {
            return periodPicker.SelectedIndex switch
            {
                0 => (DateTime.Now.AddDays(-7), DateTime.Now),
                1 => (DateTime.Now.AddMonths(-1), DateTime.Now),
                2 => (DateTime.Now.AddYears(-1), DateTime.Now),
                _ => ((DateTime)startDatePicker.Date, (DateTime)endDatePicker.Date)
            };
        }

        private async Task GenerateReport()
        {
            try
            {
                var (start, end) = GetDateRange();
                var requests = await DataService.GetAllRequests();
                var filtered = requests.Where(r => r.CreatedDate.Date >= start.Date && r.CreatedDate.Date <= end.Date).ToList();
                string reportName = $"Отчет_{start:dd.MM.yyyy}_{end:dd.MM.yyyy}";
                string filePath = formatPicker.SelectedIndex == 0 ? await PDFService.GeneratePDFReport(filtered, reportName, start, end) : await PDFService.GenerateDOCXReport(filtered, reportName, start, end);
                if (!string.IsNullOrEmpty(filePath)) { await DisplayAlert("Успех", "Отчет сформирован", "OK"); await PDFService.ShareFile(filePath, this, "Отправка отчета"); }
            }
            catch (Exception ex) { await DisplayAlert("Ошибка", ex.Message, "OK"); }
        }
    }
}