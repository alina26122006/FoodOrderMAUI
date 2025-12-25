using FoodOrderMAUI.Services;

namespace FoodOrderMAUI.Views
{
    public partial class LoginPage : ContentPage
    {
        private AuthService _authService;

        public LoginPage()
        {
            InitializeComponent();
            _authService = new AuthService();

#if DEBUG
            EmailEntry.Text = "admin@mukhambetova.kz";
            PasswordEntry.Text = "Admin123!";
#endif
        }

        private void OnEntryTextChanged(object sender, TextChangedEventArgs e)
        {
            LoginButton.IsEnabled = !string.IsNullOrWhiteSpace(EmailEntry.Text)
                                 && !string.IsNullOrWhiteSpace(PasswordEntry.Text);
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            try
            {
                LoadingIndicator.IsVisible = true;
                LoadingIndicator.IsRunning = true;
                LoginButton.IsEnabled = false;
                ErrorLabel.IsVisible = false;

                var email = EmailEntry.Text?.Trim();
                var password = PasswordEntry.Text;

                Console.WriteLine($"📧 Email: {email}");
                Console.WriteLine($"🔑 Пароль: {password?.Length} символов");

                if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                {
                    ShowError("Заполните все поля");
                    return;
                }

                await TestConnection();

                var authResponse = await _authService.LoginAsync(email, password);

                await DisplayAlert("Успешно", $"Добро пожаловать, {authResponse.Username}!", "OK");

                // Переход на главную
                Application.Current.MainPage = new AppShell();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ ОШИБКА: {ex.Message}");
                Console.WriteLine($"📋 StackTrace: {ex.StackTrace}");

                ShowError($"Ошибка: {ex.Message}\nПроверьте:\n1. Запущен ли API\n2. Настройки CORS\n3. Адрес API");
            }
            finally
            {
                LoadingIndicator.IsVisible = false;
                LoadingIndicator.IsRunning = false;
                LoginButton.IsEnabled = true;
            }
        }

        private async Task TestConnection()
        {
            try
            {
                var testClient = new HttpClient();
                testClient.Timeout = TimeSpan.FromSeconds(5);

                var response = await testClient.GetAsync("https://localhost:7224/swagger");
                Console.WriteLine($"✅ Swagger доступен: {response.StatusCode}");

                response = await testClient.GetAsync("https://localhost:7224/api");
                Console.WriteLine($"✅ API доступен: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Тест соединения провален: {ex.Message}");
                throw new Exception($"Нет соединения с API: {ex.Message}");
            }
        }

        private void OnRegisterClicked(object sender, EventArgs e)
        {
            DisplayAlert("Регистрация", "Функция регистрации находится в разработке.", "OK");
        }

        private void ShowError(string message)
        {
            ErrorLabel.Text = message;
            ErrorLabel.IsVisible = true;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}