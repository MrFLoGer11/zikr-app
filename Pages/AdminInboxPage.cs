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
    public class AdminInboxPage : ContentPage
    {
        private string _login;
        private CollectionView messagesCollectionView;
        private Picker filterPicker;

        public AdminInboxPage(string login)
        {
            _login = login;
            Title = "Обращения";
            BackgroundColor = Color.FromArgb("#E8F5E9");

            messagesCollectionView = new CollectionView();
            filterPicker = new Picker();

            BuildUI();
            LoadMessages();
        }

        private void BuildUI()
        {
            var title = new Label
            {
                Text = "📨 ОБРАЩЕНИЯ К АДМИНИСТРАТОРУ",
                FontSize = 24,
                FontAttributes = FontAttributes.Bold,
                HorizontalOptions = LayoutOptions.Center,
                TextColor = Color.FromArgb("#2E7D32"),
                Margin = new Thickness(0, 20, 0, 10)
            };

            filterPicker = new Picker
            {
                Title = "Показать",
                BackgroundColor = Colors.White,
                Margin = new Thickness(20, 5)
            };
            filterPicker.Items.Add("Все обращения");
            filterPicker.Items.Add("Открытые");
            filterPicker.Items.Add("Закрытые");
            filterPicker.SelectedIndex = 1;
            filterPicker.SelectedIndexChanged += (s, e) => LoadMessages();

            var btnRefresh = new Button
            {
                Text = "🔄 ОБНОВИТЬ",
                BackgroundColor = Color.FromArgb("#4CAF50"),
                TextColor = Colors.White,
                HeightRequest = 40,
                CornerRadius = 20,
                FontSize = 14,
                FontAttributes = FontAttributes.Bold,
                Margin = new Thickness(20, 5)
            };
            btnRefresh.Clicked += (s, e) => LoadMessages();

            messagesCollectionView = new CollectionView
            {
                Margin = new Thickness(20, 10),
                ItemTemplate = new DataTemplate(() =>
                {
                    var fromLabel = new Label
                    {
                        FontSize = 16,
                        FontAttributes = FontAttributes.Bold,
                        TextColor = Color.FromArgb("#2E7D32")
                    };
                    fromLabel.SetBinding(Label.TextProperty, "FromUser");

                    var subjectLabel = new Label
                    {
                        FontSize = 14,
                        TextColor = Color.FromArgb("#4CAF50")
                    };
                    subjectLabel.SetBinding(Label.TextProperty, "Subject");

                    var dateLabel = new Label
                    {
                        FontSize = 12,
                        TextColor = Color.FromArgb("#95A5A6")
                    };
                    dateLabel.SetBinding(Label.TextProperty,
                        new Binding("SentDate", stringFormat: "{0:dd.MM.yyyy HH:mm}"));

                    var statusLabel = new Label
                    {
                        FontSize = 12,
                        FontAttributes = FontAttributes.Bold,
                        Padding = new Thickness(8, 4),
                        HorizontalOptions = LayoutOptions.Start
                    };

                    statusLabel.BindingContextChanged += (s, e) =>
                    {
                        if (s is Label label && label.BindingContext is Message msg)
                        {
                            if (msg.Subject.Contains("✅"))
                            {
                                label.Text = "Закрыто";
                                label.BackgroundColor = Color.FromArgb("#2ECC71");
                                label.TextColor = Colors.White;
                            }
                            else
                            {
                                label.Text = "Открыто";
                                label.BackgroundColor = Color.FromArgb("#E74C3C");
                                label.TextColor = Colors.White;
                            }
                        }
                    };

                    var stack = new StackLayout
                    {
                        Padding = 10,
                        Spacing = 5,
                        Children = { fromLabel, subjectLabel, dateLabel, statusLabel }
                    };

                    var border = new Border
                    {
                        BackgroundColor = Colors.White,
                        Padding = 5,
                        Margin = new Thickness(0, 5),
                        StrokeThickness = 0,
                        StrokeShape = new RoundRectangle { CornerRadius = 10 },
                        Content = stack
                    };

                    return border;
                })
            };

            messagesCollectionView.SelectionChanged += async (s, e) =>
            {
                if (e.CurrentSelection.FirstOrDefault() is Message message)
                {
                    await ShowMessageDialog(message);
                    messagesCollectionView.SelectedItem = null;
                }
            };

            var backBtn = new Button
            {
                Text = "НАЗАД",
                BackgroundColor = Color.FromArgb("#95A5A6"),
                TextColor = Colors.White,
                HeightRequest = 50,
                CornerRadius = 25,
                FontAttributes = FontAttributes.Bold,
                Margin = new Thickness(40, 10, 40, 30)
            };
            backBtn.Clicked += async (s, e) => await Navigation.PopAsync();

            var stack = new VerticalStackLayout();
            stack.Children.Add(title);
            stack.Children.Add(filterPicker);
            stack.Children.Add(btnRefresh);
            stack.Children.Add(messagesCollectionView);
            stack.Children.Add(backBtn);

            Content = new ScrollView { Content = stack };
        }

        private async void LoadMessages()
        {
            try
            {
                var messages = await MessageService.GetInbox("admin");
                var helpMessages = messages.Where(m => m.Subject.StartsWith("❓")).ToList();

                if (filterPicker.SelectedIndex == 1)
                {
                    helpMessages = helpMessages.Where(m => !m.Subject.Contains("✅")).ToList();
                }
                else if (filterPicker.SelectedIndex == 2)
                {
                    helpMessages = helpMessages.Where(m => m.Subject.Contains("✅")).ToList();
                }

                messagesCollectionView.ItemsSource = helpMessages.OrderByDescending(m => m.SentDate);
            }
            catch (Exception)
            {
                await DisplayAlert("Ошибка", "Не удалось загрузить обращения", "OK");
            }
        }

        private async Task ShowMessageDialog(Message message)
        {
            if (message.Subject.Contains("✅"))
            {
                await DisplayAlert("Закрытое обращение",
                    $"От: {message.FromUser}\n" +
                    $"Тема: {message.Subject}\n" +
                    $"Дата: {message.SentDate:dd.MM.yyyy HH:mm}\n\n" +
                    $"Вопрос: {message.Content}", "OK");
                return;
            }

            string action = await DisplayActionSheet(
                $"Обращение от {message.FromUser}",
                "Отмена",
                null,
                "Ответить",
                "Закрыть без ответа");

            if (action == "Ответить")
            {
                string response = await DisplayPromptAsync(
                    $"Ответ для {message.FromUser}",
                    $"Тема: {message.Subject}\n\n{message.Content}\n\nВведите ваш ответ:",
                    "Отправить",
                    "Отмена"
                );

                if (!string.IsNullOrEmpty(response))
                {
                    var reply = new Message
                    {
                        FromUser = "admin",
                        ToUser = message.FromUser,
                        Subject = $"Re: {message.Subject}",
                        Content = response,
                        SentDate = DateTime.Now,
                        IsRead = false
                    };

                    await MessageService.SendMessage(reply);

                    message.Subject = message.Subject.Replace("❓", "✅") + " (закрыто)";
                    await MessageService.UpdateMessage(message);

                    await DisplayAlert("Успех", "Ответ отправлен. Обращение закрыто.", "OK");
                    LoadMessages();
                }
            }
            else if (action == "Закрыть без ответа")
            {
                bool confirm = await DisplayAlert("Закрытие",
                    "Закрыть обращение без ответа?", "Да", "Нет");

                if (confirm)
                {
                    message.Subject = message.Subject.Replace("❓", "✅") + " (закрыто)";
                    await MessageService.UpdateMessage(message);
                    await DisplayAlert("Успех", "Обращение закрыто", "OK");
                    LoadMessages();
                }
            }
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadMessages();
        }
    }
}