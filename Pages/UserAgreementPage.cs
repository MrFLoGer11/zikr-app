using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using System;
using System.Threading.Tasks;
using Zikr2.Models;

namespace Zikr2.Pages
{
    public class UserAgreementPage : ContentPage
    {
        private CheckBox agreeCheckBox;
        private Button acceptButton;
        private TaskCompletionSource<bool> tcs;

        public UserAgreementPage()
        {
            tcs = new TaskCompletionSource<bool>();
            Title = "Пользовательское соглашение";
            BackgroundColor = Color.FromArgb("#F5F5F5");
            BuildUI();
        }

        private void BuildUI()
        {
            ScrollView scrollView = new ScrollView();
            VerticalStackLayout contentStack = new VerticalStackLayout { Spacing = 15, Padding = 20 };

            Label titleLabel = new Label
            {
                Text = "ПОЛЬЗОВАТЕЛЬСКОЕ СОГЛАШЕНИЕ",
                FontSize = 22,
                FontAttributes = FontAttributes.Bold,
                TextColor = Color.FromArgb("#2E7D32"),
                HorizontalOptions = LayoutOptions.Center,
                Margin = new Thickness(0, 0, 0, 10)
            };

            Label agreementText = new Label
            {
                Text = UserAgreement.AgreementText,
                FontSize = 12,
                TextColor = Color.FromArgb("#2C3E50"),
                LineBreakMode = LineBreakMode.WordWrap
            };

            Border textBorder = new Border
            {
                BackgroundColor = Colors.White,
                Padding = 20,
                StrokeThickness = 1,
                Stroke = new SolidColorBrush(Color.FromArgb("#E0E0E0")),
                StrokeShape = new RoundRectangle { CornerRadius = 10 },
                Content = agreementText,
                MinimumHeightRequest = 500
            };

            HorizontalStackLayout agreeLayout = new HorizontalStackLayout
            {
                Spacing = 10,
                Margin = new Thickness(0, 15, 0, 0)
            };

            agreeCheckBox = new CheckBox();
            Label agreeLabel = new Label
            {
                Text = "Я ознакомлен(а) и согласен(на) с условиями пользовательского соглашения",
                FontSize = 14,
                TextColor = Color.FromArgb("#2C3E50"),
                VerticalOptions = LayoutOptions.Center
            };
            agreeLayout.Children.Add(agreeCheckBox);
            agreeLayout.Children.Add(agreeLabel);

            acceptButton = new Button
            {
                Text = "ПРИНЯТЬ И ПРОДОЛЖИТЬ",
                BackgroundColor = Color.FromArgb("#95A5A6"),
                TextColor = Colors.White,
                HeightRequest = 50,
                CornerRadius = 25,
                FontAttributes = FontAttributes.Bold,
                IsEnabled = false,
                Margin = new Thickness(0, 15, 0, 0)
            };
            acceptButton.Clicked += OnAcceptClicked;

            agreeCheckBox.CheckedChanged += (s, e) =>
            {
                acceptButton.IsEnabled = e.Value;
                acceptButton.BackgroundColor = e.Value ? Color.FromArgb("#2ECC71") : Color.FromArgb("#95A5A6");
            };

            contentStack.Children.Add(titleLabel);
            contentStack.Children.Add(textBorder);
            contentStack.Children.Add(agreeLayout);
            contentStack.Children.Add(acceptButton);

            scrollView.Content = contentStack;
            Content = scrollView;
        }

        private void OnAcceptClicked(object? sender, EventArgs e)
        {
            tcs.TrySetResult(true);
        }

        public async Task<bool> WaitForAgreement()
        {
            return await tcs.Task;
        }
    }
}