using Microsoft.Maui.Controls;
using Zikr2.Pages;
using Zikr2.Models;

namespace Zikr2
{
    public partial class App : Application
    {
        public static User? CurrentUser { get; set; }

        public App()
        {
            InitializeComponent();
            MainPage = new NavigationPage(new LoginPage());
        }
    }
}