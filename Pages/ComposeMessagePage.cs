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
    public class ComposeMessagePage : ContentPage
    {
        private string _login;
        private UserRole _role;
        private List<User> _users;
        private Message _replyToMessage;
        private Picker toUserPicker;
        private Entry subjectEntry;
        private Editor contentEditor;
        private Switch urgentSwitch;
        private Button btnSend;

        public ComposeMessagePage(string login, UserRole role, List<User> users = null, Message replyToMessage = null)
        {
            _login = login;
            _role = role;
            _users = users?.Where(u => u.Login != login && u.IsActive).ToList();
            _replyToMessage = replyToMessage;
            Title = replyToMessage != null ? "Ответ на сообщение" : "Новое сообщение";
            BuildUI();
            if (replyToMessage != null) PrefillForReply();
        }

        private void BuildUI()
        {
            ApplyTheme();
            var title = new Label { Text = _replyToMessage != null ? "✏️ ОТВЕТ НА СООБЩЕНИЕ" : "✏️ НОВОЕ СООБЩЕНИЕ", FontSize = 24, FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.Center, TextColor = UserSettingsService.GetTextColor(_login), Margin = new Thickness(0, 20, 0, 10) };
            var formBorder = new Border { BackgroundColor = UserSettingsService.GetCardColor(_login), Padding = 20, Margin = new Thickness(20, 0, 20, 20), StrokeThickness = 0, StrokeShape = new RoundRectangle { CornerRadius = 15 } };

            toUserPicker = new Picker { Title = "Кому", BackgroundColor = Color.FromArgb("#ECF0F1"), HeightRequest = 45, Margin = new Thickness(0, 0, 0, 10) };
            if (_users != null && _users.Any()) foreach (var user in _users) toUserPicker.Items.Add($"{user.FullName} ({user.Login})");
            else { toUserPicker.Items.Add("Администратор (admin)"); toUserPicker.Items.Add("Мастер (master)"); }

            subjectEntry = new Entry { Placeholder = "Тема", BackgroundColor = Color.FromArgb("#ECF0F1"), HeightRequest = 45, Margin = new Thickness(0, 0, 0, 10) };
            contentEditor = new Editor { Placeholder = "Текст сообщения...", BackgroundColor = Color.FromArgb("#ECF0F1"), HeightRequest = 150 };
            urgentSwitch = new Switch { ThumbColor = Colors.White, OnColor = Color.FromArgb("#E74C3C") };

            formBorder.Content = new VerticalStackLayout
            {
                Spacing = 5,
                Children =
                {
                    new Label { Text = "Кому:", FontAttributes = FontAttributes.Bold, TextColor = UserSettingsService.GetTextColor(_login) }, toUserPicker,
                    new Label { Text = "Тема:", FontAttributes = FontAttributes.Bold, TextColor = UserSettingsService.GetTextColor(_login) }, subjectEntry,
                    new Label { Text = "Сообщение:", FontAttributes = FontAttributes.Bold, TextColor = UserSettingsService.GetTextColor(_login) }, contentEditor,
                    new HorizontalStackLayout { Spacing = 10, Children = { new Label { Text = "Срочное", TextColor = UserSettingsService.GetTextColor(_login), VerticalOptions = LayoutOptions.Center }, urgentSwitch } }
                }
            };

            var btnCancel = new Button { Text = "ОТМЕНА", BackgroundColor = Color.FromArgb("#95A5A6"), TextColor = Colors.White, HeightRequest = 50, CornerRadius = 25, WidthRequest = 120, FontAttributes = FontAttributes.Bold };
            btnCancel.Clicked += async (s, e) => await Navigation.PopAsync();
            btnSend = new Button { Text = "ОТПРАВИТЬ", BackgroundColor = Color.FromArgb("#2ECC71"), TextColor = Colors.White, HeightRequest = 50, CornerRadius = 25, WidthRequest = 120, FontAttributes = FontAttributes.Bold };
            btnSend.Clicked += OnSendClicked;

            Content = new ScrollView { Content = new VerticalStackLayout { Spacing = 0, Children = { title, formBorder, new HorizontalStackLayout { Spacing = 10, HorizontalOptions = LayoutOptions.Center, Margin = new Thickness(0, 0, 0, 20), Children = { btnCancel, btnSend } } } } };
        }

        private void PrefillForReply()
        {
            if (_replyToMessage != null)
            {
                for (int i = 0; i < toUserPicker.Items.Count; i++) { if (toUserPicker.Items[i].Contains(_replyToMessage.FromUser)) { toUserPicker.SelectedIndex = i; break; } }
                subjectEntry.Text = _replyToMessage.Subject.StartsWith("Re:") ? _replyToMessage.Subject : $"Re: {_replyToMessage.Subject}";
                contentEditor.Text = $"\n\n--- Оригинальное сообщение от {_replyToMessage.FromUser} ({_replyToMessage.SentDate:dd.MM.yyyy HH:mm}) ---\n{_replyToMessage.Content}";
            }
        }

        private void ApplyTheme() => BackgroundColor = UserSettingsService.GetBackgroundColor(_login);

        private async void OnSendClicked(object? sender, EventArgs e)
        {
            try
            {
                if (toUserPicker.SelectedIndex == -1) { await DisplayAlert("Ошибка", "Выберите получателя", "OK"); return; }
                if (string.IsNullOrWhiteSpace(subjectEntry.Text)) { await DisplayAlert("Ошибка", "Введите тему", "OK"); return; }
                if (string.IsNullOrWhiteSpace(contentEditor.Text)) { await DisplayAlert("Ошибка", "Введите сообщение", "OK"); return; }
                string selectedItem = toUserPicker.Items[toUserPicker.SelectedIndex];
                string toUser = selectedItem.Contains("(") ? selectedItem.Substring(selectedItem.IndexOf('(') + 1, selectedItem.IndexOf(')') - selectedItem.IndexOf('(') - 1) : "admin";
                var message = new Message { FromUser = _login, ToUser = toUser, Subject = subjectEntry.Text, Content = contentEditor.Text, IsUrgent = urgentSwitch.IsToggled };
                await MessageService.SendMessage(message);
                await DisplayAlert("Успех", "Сообщение отправлено", "OK");
                await Navigation.PopAsync();
            }
            catch (Exception ex) { await DisplayAlert("Ошибка", ex.Message, "OK"); }
        }
    }
}