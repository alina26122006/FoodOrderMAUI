using FoodOrderMAUI.Services;
using FoodOrderMAUI.Views;

namespace FoodOrderMAUI
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Сначала показываем LoginPage
            MainPage = new LoginPage();
        }

        public static class ServiceHelper
        {
            public static CartService CartService { get; } = new CartService();
        }


        private async void CheckAuthStatus()
        {
            var authService = new AuthService();
            var isLoggedIn = await authService.IsLoggedInAsync();

            if (isLoggedIn)
            {
                // Если пользователь авторизован, показываем главную страницу
                MainPage = new AppShell();
            }
            else
            {
                // Если не авторизован, показываем страницу входа
                MainPage = new LoginPage();
            }
        }
    }
}