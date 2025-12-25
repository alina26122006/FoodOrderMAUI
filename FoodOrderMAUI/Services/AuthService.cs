using FoodOrderMAUI.Models;

namespace FoodOrderMAUI.Services
{
    public class AuthService
    {
        private ApiService _apiService;

        public AuthService()
        {
            _apiService = new ApiService();
        }

        public async Task<AuthResponse> LoginAsync(string email, string password)
        {
            try
            {
                var loginRequest = new LoginRequest
                {
                    Email = email,
                    Password = password
                };

                var response = await _apiService.PostAsync<AuthResponse>(
                    "auth/login", loginRequest);

                // Сохраняем токен для будущих запросов
                if (!string.IsNullOrEmpty(response.Token))
                {
                    _apiService.SetAuthToken(response.Token);

                    // Сохраняем в SecureStorage
                    await SecureStorage.SetAsync("auth_token", response.Token);
                    await SecureStorage.SetAsync("user_id", response.UserId.ToString());
                    await SecureStorage.SetAsync("user_email", response.Email);
                    await SecureStorage.SetAsync("user_role", response.Role);
                }

                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка входа: {ex.Message}");
            }
        }

        public async Task<bool> IsLoggedInAsync()
        {
            var token = await SecureStorage.GetAsync("auth_token");
            return !string.IsNullOrEmpty(token);
        }

        public async Task<string> GetTokenAsync()
        {
            return await SecureStorage.GetAsync("auth_token") ?? string.Empty;
        }

        public async Task LogoutAsync()
        {
            SecureStorage.Remove("auth_token");
            SecureStorage.Remove("user_id");
            SecureStorage.Remove("user_email");
            SecureStorage.Remove("user_role");
        }
    }
}