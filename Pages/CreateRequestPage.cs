using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Zikr2.Services;
using Zikr2.Models;
using Zikr2.Services;

namespace Zikr2.Pages
{
    public class CreateRequestPage : ContentPage
    {
        private string _userLogin;
        private Picker equipmentPicker;
        private Entry customEquipmentEntry;
        private Entry numberEntry;
        private Editor problemEditor;
        private Picker workshopPicker;
        private Entry customWorkshopEntry;
        private Picker priorityPicker;
        private CheckBox customEquipmentCheckBox;
        private CheckBox customWorkshopCheckBox;
        private bool useCustomEquipment = false;
        private bool useCustomWorkshop = false;

        private readonly List<string> _commonProblems = new List<string>
        {
            "Не включается", "Нестабильные показания", "Нет сигнала",
            "Обрыв цепи", "Короткое замыкание", "Механическое повреждение",
            "Износ деталей", "Утечка", "Перегрев", "Шум при работе",
            "Вибрация", "Не калибруется", "Ошибка на дисплее"
        };

        public CreateRequestPage(string userLogin)
        {
            _userLogin = userLogin ?? string.Empty;
            Title = "Новая заявка";
            BuildUI();
        }

        private void BuildUI()
        {
            ApplyTheme();

            var title = new Label
            {
                Text = "СОЗДАНИЕ ЗАЯВКИ",
                FontSize = 24,
                FontAttributes = FontAttributes.Bold,
                HorizontalOptions = LayoutOptions.Center,
                TextColor = UserSettingsService.GetTextColor(_userLogin),
                Margin = new Thickness(0, 20, 0, 10)
            };

            var formBorder = new Border
            {
                BackgroundColor = UserSettingsService.GetCardColor(_userLogin),
                Padding = 20,
                Margin = new Thickness(20, 0, 20, 20),
                StrokeThickness = 0,
                StrokeShape = new RoundRectangle { CornerRadius = 15 }
            };

            var customEquipmentLayout = new HorizontalStackLayout
            {
                Spacing = 10,
                Children =
                {
                    new Label { Text = "Ввести вручную", TextColor = UserSettingsService.GetTextColor(_userLogin), VerticalOptions = LayoutOptions.Center },
                    (customEquipmentCheckBox = new CheckBox())
                }
            };
            customEquipmentCheckBox.CheckedChanged += OnCustomEquipmentChanged;

            equipmentPicker = new Picker
            {
                Title = "Выберите оборудование",
                BackgroundColor = Color.FromArgb("#ECF0F1"),
                HeightRequest = 45,
                Margin = new Thickness(0, 0, 0, 10)
            };
            foreach (var name in EquipmentTypeExtensions.GetAllDisplayNames())
                equipmentPicker.Items.Add(name);

            customEquipmentEntry = new Entry
            {
                Placeholder = "Введите название оборудования",
                BackgroundColor = Color.FromArgb("#ECF0F1"),
                HeightRequest = 45,
                Margin = new Thickness(0, 0, 0, 10),
                IsVisible = false
            };

            numberEntry = new Entry
            {
                Placeholder = "Заводской номер",
                BackgroundColor = Color.FromArgb("#ECF0F1"),
                HeightRequest = 45,
                Margin = new Thickness(0, 0, 0, 10)
            };

            var customWorkshopLayout = new HorizontalStackLayout
            {
                Spacing = 10,
                Children =
                {
                    new Label { Text = "Указать вручную", TextColor = UserSettingsService.GetTextColor(_userLogin), VerticalOptions = LayoutOptions.Center },
                    (customWorkshopCheckBox = new CheckBox())
                }
            };
            customWorkshopCheckBox.CheckedChanged += OnCustomWorkshopChanged;

            workshopPicker = new Picker
            {
                Title = "Выберите цех",
                BackgroundColor = Color.FromArgb("#ECF0F1"),
                HeightRequest = 45,
                Margin = new Thickness(0, 0, 0, 10)
            };
            foreach (var name in new List<string> { "Цех-1", "Цех-2", "Цех-3", "Цех-4" })
                workshopPicker.Items.Add(name);

            customWorkshopEntry = new Entry
            {
                Placeholder = "Введите место (цех, участок...)",
                BackgroundColor = Color.FromArgb("#ECF0F1"),
                HeightRequest = 45,
                Margin = new Thickness(0, 0, 0, 10),
                IsVisible = false
            };

            priorityPicker = new Picker
            {
                Title = "Приоритет",
                BackgroundColor = Color.FromArgb("#ECF0F1"),
                HeightRequest = 45,
                Margin = new Thickness(0, 0, 0, 10)
            };
            priorityPicker.Items.Add("Низкий");
            priorityPicker.Items.Add("Средний");
            priorityPicker.Items.Add("Высокий");
            priorityPicker.SelectedIndex = 1;

            var problemPicker = new Picker
            {
                Title = "Выберите типовую проблему",
                BackgroundColor = Color.FromArgb("#ECF0F1"),
                HeightRequest = 45,
                Margin = new Thickness(0, 0, 0, 10)
            };
            problemPicker.Items.Add("Другое (ввести вручную)");
            foreach (var problem in _commonProblems)
                problemPicker.Items.Add(problem);
            problemPicker.SelectedIndexChanged += (s, e) =>
            {
                if (problemPicker.SelectedIndex > 0 && problemPicker.Items.Count > problemPicker.SelectedIndex)
                    problemEditor.Text = problemPicker.Items[problemPicker.SelectedIndex];
            };

            problemEditor = new Editor
            {
                Placeholder = "Или опишите проблему подробно...",
                BackgroundColor = Color.FromArgb("#ECF0F1"),
                HeightRequest = 100
            };

            formBorder.Content = new VerticalStackLayout
            {
                Spacing = 5,
                Children =
                {
                    new Label { Text = "Оборудование:", FontAttributes = FontAttributes.Bold, TextColor = UserSettingsService.GetTextColor(_userLogin) },
                    customEquipmentLayout,
                    equipmentPicker,
                    customEquipmentEntry,
                    new Label { Text = "Зав. номер:", FontAttributes = FontAttributes.Bold, TextColor = UserSettingsService.GetTextColor(_userLogin) },
                    numberEntry,
                    new Label { Text = "Цех/Место:", FontAttributes = FontAttributes.Bold, TextColor = UserSettingsService.GetTextColor(_userLogin) },
                    customWorkshopLayout,
                    workshopPicker,
                    customWorkshopEntry,
                    new Label { Text = "Приоритет:", FontAttributes = FontAttributes.Bold, TextColor = UserSettingsService.GetTextColor(_userLogin) },
                    priorityPicker,
                    new Label { Text = "Описание проблемы:", FontAttributes = FontAttributes.Bold, TextColor = UserSettingsService.GetTextColor(_userLogin) },
                    problemPicker,
                    problemEditor
                }
            };

            var btnCancel = new Button
            {
                Text = "ОТМЕНА",
                BackgroundColor = Color.FromArgb("#95A5A6"),
                TextColor = Colors.White,
                HeightRequest = 50,
                CornerRadius = 25,
                WidthRequest = 120,
                FontAttributes = FontAttributes.Bold
            };
            btnCancel.Clicked += async (s, e) => await Navigation.PopAsync();

            var btnCreate = new Button
            {
                Text = "СОЗДАТЬ",
                BackgroundColor = Color.FromArgb("#2ECC71"),
                TextColor = Colors.White,
                HeightRequest = 50,
                CornerRadius = 25,
                WidthRequest = 120,
                FontAttributes = FontAttributes.Bold
            };
            btnCreate.Clicked += OnCreateRequest;

            Content = new ScrollView
            {
                Content = new VerticalStackLayout
                {
                    Spacing = 0,
                    Children = { title, formBorder, new HorizontalStackLayout { Spacing = 10, HorizontalOptions = LayoutOptions.Center, Margin = new Thickness(0, 0, 0, 20), Children = { btnCancel, btnCreate } } }
                }
            };
        }

        private void ApplyTheme() => BackgroundColor = UserSettingsService.GetBackgroundColor(_userLogin);
        private void OnCustomEquipmentChanged(object? s, CheckedChangedEventArgs e) { useCustomEquipment = e.Value; equipmentPicker.IsVisible = !useCustomEquipment; customEquipmentEntry.IsVisible = useCustomEquipment; }
        private void OnCustomWorkshopChanged(object? s, CheckedChangedEventArgs e) { useCustomWorkshop = e.Value; workshopPicker.IsVisible = !useCustomWorkshop; customWorkshopEntry.IsVisible = useCustomWorkshop; }

        private async void OnCreateRequest(object? sender, EventArgs e)
        {
            try
            {
                string equipmentName;
                if (useCustomEquipment)
                {
                    if (string.IsNullOrWhiteSpace(customEquipmentEntry?.Text)) { await DisplayAlert("Ошибка", "Введите название оборудования", "OK"); return; }
                    equipmentName = customEquipmentEntry.Text;
                }
                else
                {
                    if (equipmentPicker?.SelectedIndex == -1) { await DisplayAlert("Ошибка", "Выберите оборудование", "OK"); return; }
                    equipmentName = equipmentPicker?.Items[equipmentPicker.SelectedIndex] ?? string.Empty;
                }

                string workshop;
                if (useCustomWorkshop)
                {
                    if (string.IsNullOrWhiteSpace(customWorkshopEntry?.Text)) { await DisplayAlert("Ошибка", "Введите место", "OK"); return; }
                    workshop = customWorkshopEntry.Text;
                }
                else
                {
                    if (workshopPicker?.SelectedIndex == -1) { await DisplayAlert("Ошибка", "Выберите цех", "OK"); return; }
                    workshop = workshopPicker?.Items[workshopPicker.SelectedIndex] ?? "Цех-1";
                }

                if (priorityPicker?.SelectedIndex == -1) { await DisplayAlert("Ошибка", "Выберите приоритет", "OK"); return; }
                if (string.IsNullOrWhiteSpace(problemEditor?.Text)) { await DisplayAlert("Ошибка", "Введите описание проблемы", "OK"); return; }

                var request = new WorkRequest
                {
                    EquipmentName = equipmentName,
                    EquipmentNumber = numberEntry?.Text ?? string.Empty,
                    Location = workshop,
                    Workshop = workshop,
                    ProblemDescription = problemEditor.Text,
                    Priority = (PriorityLevel)(priorityPicker?.SelectedIndex ?? 1),
                    CreatedBy = _userLogin
                };

                await DataService.CreateRequest(request);
                await DisplayAlert("Успех", "Заявка создана!", "OK");
                await Navigation.PopAsync();
            }
            catch (Exception ex) { await DisplayAlert("Ошибка", ex.Message, "OK"); }
        }
    }
}