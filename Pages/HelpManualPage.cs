using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using System;
using System.Threading.Tasks;
using Zikr2.Services;

namespace Zikr2.Pages
{
    public class HelpManualPage : ContentPage
    {
        private string _login;
        private string _role;
        private string _userName;

        public HelpManualPage(string login, string role, string userName)
        {
            _login = login;
            _role = role;
            _userName = userName;
            Title = "Помощь";
            BackgroundColor = UserSettingsService.GetBackgroundColor(_login);
            BuildUI();
        }

        private void BuildUI()
        {
            var scrollView = new ScrollView();
            var mainStack = new VerticalStackLayout { Spacing = 15, Padding = 20 };

            var titleLabel = new Label
            {
                Text = "МЕТОДИЧЕСКИЕ РЕКОМЕНДАЦИИ",
                FontSize = 24,
                FontAttributes = FontAttributes.Bold,
                TextColor = UserSettingsService.GetTextColor(_login),
                HorizontalOptions = LayoutOptions.Center,
                Margin = new Thickness(0, 0, 0, 10)
            };

            var roleLabel = new Label
            {
                Text = $"Роль: {_role}",
                FontSize = 16,
                TextColor = Color.FromArgb("#7F8C8D"),
                HorizontalOptions = LayoutOptions.Center,
                Margin = new Thickness(0, 0, 0, 20)
            };

            var infoCard = new Border
            {
                BackgroundColor = UserSettingsService.GetCardColor(_login),
                Padding = 20,
                StrokeThickness = 0,
                StrokeShape = new RoundRectangle { CornerRadius = 15 },
                Margin = new Thickness(0, 0, 0, 20)
            };

            var infoText = new Label
            {
                Text = GetManualPreview(),
                FontSize = 14,
                TextColor = UserSettingsService.GetTextColor(_login),
                LineBreakMode = LineBreakMode.WordWrap
            };
            infoCard.Content = infoText;

            var downloadButton = new Button
            {
                Text = "СКАЧАТЬ ПОЛНОЕ РУКОВОДСТВО",
                BackgroundColor = Color.FromArgb("#3498DB"),
                TextColor = Colors.White,
                HeightRequest = 60,
                CornerRadius = 15,
                FontAttributes = FontAttributes.Bold,
                FontSize = 14,
                Margin = new Thickness(0, 10, 0, 10)
            };
            downloadButton.Clicked += OnDownloadManualClicked;

            var helpButton = new Button
            {
                Text = "ОБРАТИТЬСЯ К АДМИНИСТРАТОРУ",
                BackgroundColor = Color.FromArgb("#E74C3C"),
                TextColor = Colors.White,
                HeightRequest = 50,
                CornerRadius = 25,
                FontAttributes = FontAttributes.Bold,
                FontSize = 13,
                Margin = new Thickness(0, 10, 0, 10)
            };
            helpButton.Clicked += OnHelpClicked;

            var backButton = new Button
            {
                Text = "НАЗАД",
                BackgroundColor = Color.FromArgb("#95A5A6"),
                TextColor = Colors.White,
                HeightRequest = 50,
                CornerRadius = 25,
                FontAttributes = FontAttributes.Bold,
                Margin = new Thickness(0, 20, 0, 0)
            };
            backButton.Clicked += async (s, e) => await Navigation.PopAsync();

            mainStack.Children.Add(titleLabel);
            mainStack.Children.Add(roleLabel);
            mainStack.Children.Add(infoCard);
            mainStack.Children.Add(downloadButton);
            mainStack.Children.Add(helpButton);
            mainStack.Children.Add(backButton);

            scrollView.Content = mainStack;
            Content = scrollView;
        }

        private string GetManualPreview()
        {
            if (_role == "Администратор")
            {
                return "АДМИНИСТРАТОР\n\n" +
                       "1. УПРАВЛЕНИЕ ПОЛЬЗОВАТЕЛЯМИ\n" +
                       "   - Добавление новых пользователей\n" +
                       "   - Редактирование ролей\n" +
                       "   - Блокировка учетных записей\n\n" +
                       "2. СТАТИСТИКА И ОТЧЕТЫ\n" +
                       "   - Просмотр дашборда\n" +
                       "   - Формирование отчетов\n" +
                       "   - Топ сотрудников\n\n" +
                       "3. ОБРАЩЕНИЯ\n" +
                       "   - Просмотр обращений\n" +
                       "   - Ответы сотрудникам\n\n" +
                       "Для получения полной версии нажмите кнопку 'Скачать'.";
            }
            else if (_role == "Мастер")
            {
                return "МАСТЕР\n\n" +
                       "1. УПРАВЛЕНИЕ ЗАЯВКАМИ\n" +
                       "   - Просмотр всех заявок\n" +
                       "   - Фильтрация по статусу\n" +
                       "   - Взятие заявок в работу\n" +
                       "   - Завершение заявок\n\n" +
                       "2. ЭФФЕКТИВНОСТЬ\n" +
                       "   - Отслеживание процента выполнения\n\n" +
                       "3. СООБЩЕНИЯ\n" +
                       "   - Общение с администратором\n" +
                       "   - Общение со слесарями\n\n" +
                       "Для получения полной версии нажмите кнопку 'Скачать'.";
            }
            else
            {
                return "СОТРУДНИК\n\n" +
                       "1. СОЗДАНИЕ ЗАЯВКИ\n" +
                       "   - Выбор оборудования\n" +
                       "   - Указание места\n" +
                       "   - Выбор приоритета\n" +
                       "   - Описание проблемы\n\n" +
                       "2. ПРОСМОТР ЗАЯВОК\n" +
                       "   - Мои заявки\n" +
                       "   - Статус выполнения\n\n" +
                       "3. ОБРАЩЕНИЯ\n" +
                       "   - Отправка вопросов\n\n" +
                       "Для получения полной версии нажмите кнопку 'Скачать'.";
            }
        }

        private async void OnDownloadManualClicked(object? sender, EventArgs e)
        {
            try
            {
                string filePath = await ManualService.GenerateManualDoc(_role, _userName);
                if (!string.IsNullOrEmpty(filePath))
                {
                    bool share = await DisplayAlert("Руководство создано", "Файл руководства создан. Отправить?", "Да, отправить", "Сохранить локально");
                    if (share)
                    {
                        await ManualService.ShareManual(filePath, this);
                    }
                    else
                    {
                        await DisplayAlert("Файл сохранен", $"Руководство сохранено по пути:\n{filePath}", "OK");
                    }
                }
                else
                {
                    await DisplayAlert("Ошибка", "Не удалось создать руководство", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", ex.Message, "OK");
            }
        }

        private async void OnHelpClicked(object? sender, EventArgs e)
        {
            string question = await DisplayPromptAsync("Обращение к администратору", "Опишите ваш вопрос или проблему:", "Отправить", "Отмена", maxLength: 500);
            if (!string.IsNullOrEmpty(question))
            {
                await TicketService.CreateTicket(_login, _userName, "Вопрос по руководству пользователя", question);
                await DisplayAlert("Успех", "Ваше обращение отправлено администратору", "OK");
            }
        }
    }
}