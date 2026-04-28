using Microsoft.Maui.Controls;
using  Zikr2.Models;
using Zikr2.Services;
using System;
using System.Linq;

namespace Zikr2.Pages
{
    public class TestMessagePage : ContentPage
    {
        public TestMessagePage()
        {
            Title = "Тест сообщений";

            var btnSendAsPetrov = new Button
            {
                Text = "Отправить как Петров → Админу",
                BackgroundColor = Color.FromArgb("#3498DB"),
                TextColor = Colors.White,
                Margin = 20,
                HeightRequest = 50
            };

            var btnSendAsIvanov = new Button
            {
                Text = "Отправить как Иванов → Админу",
                BackgroundColor = Color.FromArgb("#2ECC71"),
                TextColor = Colors.White,
                Margin = 20,
                HeightRequest = 50
            };

            var btnCheckAdmin = new Button
            {
                Text = "Проверить сообщения для admin",
                BackgroundColor = Color.FromArgb("#F39C12"),
                TextColor = Colors.White,
                Margin = 20,
                HeightRequest = 50
            };

            var resultLabel = new Label
            {
                Text = "",
                Margin = 20
            };

            btnSendAsPetrov.Clicked += async (s, e) =>
            {
                var msg = new Message
                {
                    FromUser = "Слесарь Петров",
                    ToUser = "admin",
                    Subject = "Тест от Петрова",
                    Content = "Привет админ! Это тестовое сообщение."
                };

                await MessageService.SendMessage(msg);
                resultLabel.Text = "Сообщение от Петрова отправлено!";
            };

            btnSendAsIvanov.Clicked += async (s, e) =>
            {
                var msg = new Message
                {
                    FromUser = "Слесарь Иванов",
                    ToUser = "admin",
                    Subject = "Тест от Иванова",
                    Content = "Привет админ! Второе тестовое сообщение."
                };

                await MessageService.SendMessage(msg);
                resultLabel.Text = "Сообщение от Иванова отправлено!";
            };

            btnCheckAdmin.Clicked += async (s, e) =>
            {
                var msgs = await MessageService.GetInbox("admin");
                if (msgs.Any())
                {
                    resultLabel.Text = $"Найдено {msgs.Count} сообщений:\n";
                    foreach (var m in msgs)
                    {
                        resultLabel.Text += $"• От: {m.FromUser} - {m.Subject}\n";
                    }
                }
                else
                {
                    resultLabel.Text = "Нет сообщений для admin";
                }
            };

            Content = new StackLayout
            {
                Children = { btnSendAsPetrov, btnSendAsIvanov, btnCheckAdmin, resultLabel }
            };
        }
    }
}