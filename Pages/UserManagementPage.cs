using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Zikr2.Models;
using Zikr2.Services;

namespace Zikr2.Pages
{
    public class UserManagementPage : ContentPage
    {
        private CollectionView usersCollectionView;
        private Entry searchEntry;
        private Picker roleFilterPicker;

        public UserManagementPage()
        {
            Title = "Управление пользователями";
            BackgroundColor = Color.FromArgb("#F5F5F5");
            BuildUI();
            LoadUsers();
        }

        private void BuildUI()
        {
            var title = new Label
            {
                Text = "👥 УПРАВЛЕНИЕ ПОЛЬЗОВАТЕЛЯМИ",
                FontSize = 24,
                FontAttributes = FontAttributes.Bold,
                HorizontalOptions = LayoutOptions.Center,
                TextColor = Color.FromArgb("#2C3E50"),
                Margin = new Thickness(0, 20, 0, 10)
            };

            searchEntry = new Entry
            {
                Placeholder = "🔍 Поиск по имени или логину...",
                BackgroundColor = Colors.White,
                HeightRequest = 45,
                Margin = new Thickness(20, 10, 20, 5)
            };
            searchEntry.TextChanged += (s, e) => FilterUsers();

            roleFilterPicker = new Picker
            {
                Title = "Фильтр по роли",
                BackgroundColor = Colors.White,
                HeightRequest = 45,
                Margin = new Thickness(20, 5, 20, 10)
            };
            roleFilterPicker.Items.Add("Все");
            roleFilterPicker.Items.Add("Администратор");
            roleFilterPicker.Items.Add("Мастер");
            roleFilterPicker.Items.Add("Слесарь");
            roleFilterPicker.SelectedIndex = 0;
            roleFilterPicker.SelectedIndexChanged += (s, e) => FilterUsers();

            var btnAdd = new Button
            {
                Text = "➕ ДОБАВИТЬ ПОЛЬЗОВАТЕЛЯ",
                BackgroundColor = Color.FromArgb("#2ECC71"),
                TextColor = Colors.White,
                HeightRequest = 50,
                CornerRadius = 25,
                FontAttributes = FontAttributes.Bold,
                Margin = new Thickness(20, 5, 20, 10)
            };
            btnAdd.Clicked += OnAddUserClicked;

            usersCollectionView = new CollectionView
            {
                Margin = new Thickness(20, 0, 20, 0),
                ItemTemplate = new DataTemplate(() =>
                {
                    var avatarBorder = new Border
                    {
                        WidthRequest = 50,
                        HeightRequest = 50,
                        BackgroundColor = Color.FromArgb("#3498DB"),
                        StrokeThickness = 0,
                        StrokeShape = new RoundRectangle { CornerRadius = 25 }
                    };
                    avatarBorder.Content = new Label { Text = "👤", FontSize = 24, TextColor = Colors.White, HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.Center };

                    var nameLabel = new Label { FontSize = 16, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#2C3E50") };
                    nameLabel.SetBinding(Label.TextProperty, "FullName");
                    var loginLabel = new Label { FontSize = 12, TextColor = Color.FromArgb("#7F8C8D") };
                    loginLabel.SetBinding(Label.TextProperty, "Login");
                    var roleLabel = new Label { FontSize = 12, FontAttributes = FontAttributes.Bold, Padding = new Thickness(8, 4) };
                    roleLabel.SetBinding(Label.TextProperty, "Role");
                    var statusLabel = new Label { FontSize = 10, TextColor = Colors.White, Padding = new Thickness(6, 3) };
                    statusLabel.SetBinding(Label.TextProperty, new Binding("IsActive", converter: new StatusActiveConverter()));

                    roleLabel.BindingContextChanged += (s, e) => { if (s is Label label && label.BindingContext is User user) label.BackgroundColor = GetRoleColor(user.Role); };
                    statusLabel.BindingContextChanged += (s, e) => { if (s is Label label && label.BindingContext is User user) { label.BackgroundColor = user.IsActive ? Color.FromArgb("#2ECC71") : Color.FromArgb("#E74C3C"); label.Text = user.IsActive ? "Активен" : "Заблокирован"; } };

                    var btnEdit = new Button { Text = "✏️", BackgroundColor = Color.FromArgb("#F39C12"), TextColor = Colors.White, WidthRequest = 40, HeightRequest = 40, CornerRadius = 20, FontSize = 16 };
                    btnEdit.SetBinding(Button.CommandParameterProperty, "Id");
                    btnEdit.Clicked += OnEditUserClicked;
                    var btnToggle = new Button { Text = "🔒", BackgroundColor = Color.FromArgb("#3498DB"), TextColor = Colors.White, WidthRequest = 40, HeightRequest = 40, CornerRadius = 20, FontSize = 16 };
                    btnToggle.SetBinding(Button.CommandParameterProperty, "Id");
                    btnToggle.Clicked += OnToggleUserClicked;

                    return new Border
                    {
                        BackgroundColor = Colors.White,
                        Padding = 5,
                        Margin = new Thickness(0, 5),
                        StrokeThickness = 0,
                        StrokeShape = new RoundRectangle { CornerRadius = 15 },
                        Content = new StackLayout
                        {
                            Children = {
                                new StackLayout { Padding = 15, Spacing = 10, Children = { new HorizontalStackLayout { Spacing = 10, Children = { avatarBorder, new VerticalStackLayout { Spacing = 2, Children = { nameLabel, loginLabel } } } }, new HorizontalStackLayout { Spacing = 10, Children = { roleLabel, statusLabel } } } },
                                new HorizontalStackLayout { Spacing = 10, HorizontalOptions = LayoutOptions.End, Children = { btnEdit, btnToggle } }
                            }
                        }
                    };
                })
            };

            var backBtn = new Button
            {
                Text = "НАЗАД",
                BackgroundColor = Color.FromArgb("#95A5A6"),
                TextColor = Colors.White,
                HeightRequest = 50,
                CornerRadius = 25,
                FontAttributes = FontAttributes.Bold,
                Margin = new Thickness(40, 20, 40, 30)
            };
            backBtn.Clicked += async (s, e) => await Navigation.PopAsync();

            Content = new ScrollView
            {
                Content = new VerticalStackLayout
                {
                    Children = { title, searchEntry, roleFilterPicker, btnAdd, usersCollectionView, backBtn }
                }
            };
        }

        private Color GetRoleColor(UserRole role) => role switch
        {
            UserRole.Администратор => Color.FromArgb("#E74C3C"),
            UserRole.Мастер => Color.FromArgb("#F39C12"),
            UserRole.Слесарь => Color.FromArgb("#3498DB"),
            _ => Colors.Gray
        };

        private async 
        Task
LoadUsers()
        {
            var users = await UserService.GetAllUsers();
            usersCollectionView.ItemsSource = users;
        }

        private async void FilterUsers()
        {
            var users = await UserService.GetAllUsers();
            if (!string.IsNullOrWhiteSpace(searchEntry?.Text))
                users = users.Where(u => u.FullName.Contains(searchEntry.Text, StringComparison.OrdinalIgnoreCase) || u.Login.Contains(searchEntry.Text, StringComparison.OrdinalIgnoreCase)).ToList();
            if (roleFilterPicker?.SelectedIndex > 0)
            {
                var role = roleFilterPicker.SelectedIndex switch
                {
                    1 => UserRole.Администратор,
                    2 => UserRole.Мастер,
                    3 => UserRole.Слесарь,
                    _ => UserRole.Слесарь
                };
                users = users.Where(u => u.Role == role).ToList();
            }
            usersCollectionView.ItemsSource = users;
        }

        private async void OnAddUserClicked(object? sender, EventArgs e) => await Navigation.PushAsync(new EditUserPage(null));

        private async void OnEditUserClicked(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is int userId)
            {
                var user = await UserService.GetUserById(userId);
                if (user != null) await Navigation.PushAsync(new EditUserPage(user));
            }
        }

        private async void OnToggleUserClicked(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is int userId)
            {
                var user = await UserService.GetUserById(userId);
                if (user != null)
                {
                    user.IsActive = !user.IsActive;
                    await UserService.UpdateUser(user);
                    await LoadUsers();
                    await DisplayAlert("Успех", $"Пользователь {(user.IsActive ? "активирован" : "заблокирован")}", "OK");
                }
            }
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadUsers();
        }
    }

    public class StatusActiveConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return (value is bool isActive && isActive) ? "Активен" : "Заблокирован";
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}