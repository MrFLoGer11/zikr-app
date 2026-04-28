using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using System;
using System.Collections.Generic;
using Zikr2.Services;
using Zikr2.Models;
using Zikr2.Services;

namespace Zikr2.Pages
{
    public class RequestDetailsPage : ContentPage
    {
        private WorkRequest _request;
        private string _userLogin;
        private bool _isMaster;
        private Editor solutionEditor;
        private Picker workshopPicker;
        private Entry customWorkshopEntry;
        private CheckBox customWorkshopCheckBox;
        private bool useCustomWorkshop = false;

        public RequestDetailsPage(WorkRequest request, string userLogin, bool isMaster)
        {
            _request = request ?? new WorkRequest();
            _userLogin = userLogin ?? string.Empty;
            _isMaster = isMaster;
            Title = $"Заявка #{request.Id}";
            BuildUI();
        }

        private void BuildUI()
        {
            ApplyTheme();

            var infoBorder = new Border
            {
                BackgroundColor = UserSettingsService.GetCardColor(_userLogin),
                Padding = 20,
                Margin = new Thickness(20, 20, 20, 10),
                StrokeThickness = 0,
                StrokeShape = new RoundRectangle { CornerRadius = 15 }
            };
            var infoLayout = new VerticalStackLayout { Spacing = 10 };
            AddInfoRow(infoLayout, "Оборудование:", _request.EquipmentName);
            if (!string.IsNullOrEmpty(_request.EquipmentNumber)) AddInfoRow(infoLayout, "Зав. номер:", _request.EquipmentNumber);
            AddInfoRow(infoLayout, "Место:", _request.Location);
            AddInfoRow(infoLayout, "Цех:", _request.Workshop);
            AddInfoRow(infoLayout, "Описание:", _request.ProblemDescription);
            AddInfoRow(infoLayout, "Приоритет:", _request.Priority.ToString());
            AddInfoRow(infoLayout, "Статус:", _request.Status.ToString());
            AddInfoRow(infoLayout, "Создал:", _request.CreatedBy);
            AddInfoRow(infoLayout, "Создано:", _request.CreatedDate.ToString("dd.MM.yyyy HH:mm"));
            if (!string.IsNullOrEmpty(_request.AssignedTo)) AddInfoRow(infoLayout, "Исполнитель:", _request.AssignedTo);
            if (_request.StartDate.HasValue) AddInfoRow(infoLayout, "Начало:", _request.StartDate.Value.ToString("dd.MM.yyyy HH:mm"));
            if (_request.CompletionDate.HasValue) AddInfoRow(infoLayout, "Завершено:", _request.CompletionDate.Value.ToString("dd.MM.yyyy HH:mm"));
            if (!string.IsNullOrEmpty(_request.Solution)) AddInfoRow(infoLayout, "Решение:", _request.Solution);
            infoBorder.Content = infoLayout;

            var solutionBorder = new Border
            {
                BackgroundColor = UserSettingsService.GetCardColor(_userLogin),
                Padding = 20,
                Margin = new Thickness(20, 5, 20, 10),
                StrokeThickness = 0,
                StrokeShape = new RoundRectangle { CornerRadius = 15 },
                IsVisible = _isMaster && _request.Status == RequestStatus.ВРаботе
            };
            solutionEditor = new Editor { Placeholder = "Что сделано...", BackgroundColor = Color.FromArgb("#ECF0F1"), HeightRequest = 80, Text = _request.Solution };
            var workshopTitle = new Label { Text = "Цех, где произошла поломка:", FontAttributes = FontAttributes.Bold, TextColor = UserSettingsService.GetTextColor(_userLogin) };
            var customWorkshopLayout = new HorizontalStackLayout { Spacing = 10, Children = { new Label { Text = "Указать вручную", TextColor = UserSettingsService.GetTextColor(_userLogin), VerticalOptions = LayoutOptions.Center }, (customWorkshopCheckBox = new CheckBox()) } };
            customWorkshopCheckBox.CheckedChanged += (s, e) => { useCustomWorkshop = e.Value; workshopPicker.IsVisible = !useCustomWorkshop; customWorkshopEntry.IsVisible = useCustomWorkshop; };
            workshopPicker = new Picker { Title = "Выберите цех", BackgroundColor = Color.FromArgb("#ECF0F1"), HeightRequest = 45, Margin = new Thickness(0, 0, 0, 10) };
            foreach (var name in new List<string> { "Цех-1", "Цех-2", "Цех-3", "Цех-4" }) workshopPicker.Items.Add(name);
            if (!string.IsNullOrEmpty(_request.Workshop) && new List<string> { "Цех-1", "Цех-2", "Цех-3", "Цех-4" }.Contains(_request.Workshop)) workshopPicker.SelectedIndex = new List<string> { "Цех-1", "Цех-2", "Цех-3", "Цех-4" }.IndexOf(_request.Workshop);
            customWorkshopEntry = new Entry { Placeholder = "Введите место (цех, участок...)", BackgroundColor = Color.FromArgb("#ECF0F1"), HeightRequest = 45, Margin = new Thickness(0, 0, 0, 10), IsVisible = false, Text = _request.Workshop };
            solutionBorder.Content = new VerticalStackLayout { Spacing = 10, Children = { new Label { Text = "Решение:", FontAttributes = FontAttributes.Bold }, solutionEditor, workshopTitle, customWorkshopLayout, workshopPicker, customWorkshopEntry } };

            var btnBack = new Button { Text = "НАЗАД", BackgroundColor = Color.FromArgb("#95A5A6"), TextColor = Colors.White, HeightRequest = 50, CornerRadius = 25, WidthRequest = 120, FontAttributes = FontAttributes.Bold };
            btnBack.Clicked += async (s, e) => await Navigation.PopAsync();
            var buttonsLayout = new HorizontalStackLayout { Spacing = 10, HorizontalOptions = LayoutOptions.Center, Margin = new Thickness(0, 0, 0, 20), Children = { btnBack } };
            if (_isMaster && _request.Status == RequestStatus.ВРаботе)
            {
                var btnComplete = new Button { Text = "ВЫПОЛНЕНО", BackgroundColor = Color.FromArgb("#2ECC71"), TextColor = Colors.White, HeightRequest = 50, CornerRadius = 25, WidthRequest = 120, FontAttributes = FontAttributes.Bold };
                btnComplete.Clicked += OnCompleteClicked;
                buttonsLayout.Children.Add(btnComplete);
            }

            Content = new ScrollView { Content = new VerticalStackLayout { Spacing = 0, Children = { infoBorder, solutionBorder, buttonsLayout } } };
        }

        private void ApplyTheme() => BackgroundColor = UserSettingsService.GetBackgroundColor(_userLogin);
        private void AddInfoRow(VerticalStackLayout layout, string label, string value) => layout.Children.Add(new HorizontalStackLayout { Spacing = 5, Children = { new Label { Text = label, FontAttributes = FontAttributes.Bold, WidthRequest = 100, TextColor = UserSettingsService.GetTextColor(_userLogin) }, new Label { Text = value, TextColor = UserSettingsService.GetTextColor(_userLogin) } } });

        private async void OnCompleteClicked(object? sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(solutionEditor?.Text)) { await DisplayAlert("Ошибка", "Введите решение", "OK"); return; }
                string workshop;
                if (useCustomWorkshop)
                {
                    if (string.IsNullOrWhiteSpace(customWorkshopEntry?.Text)) { await DisplayAlert("Ошибка", "Введите место поломки", "OK"); return; }
                    workshop = customWorkshopEntry.Text;
                }
                else
                {
                    if (workshopPicker?.SelectedIndex == -1) { await DisplayAlert("Ошибка", "Выберите цех", "OK"); return; }
                    workshop = workshopPicker?.Items[workshopPicker.SelectedIndex] ?? "Цех-1";
                }
                _request.Workshop = workshop;
                _request.Solution = solutionEditor.Text;
                _request.Status = RequestStatus.Готово;
                _request.CompletionDate = DateTime.Now;
                await DataService.UpdateRequest(_request);
                await DisplayAlert("Успех", "Заявка выполнена!", "OK");
                await Navigation.PopAsync();
            }
            catch (Exception ex) { await DisplayAlert("Ошибка", ex.Message, "OK"); }
        }
    }
}