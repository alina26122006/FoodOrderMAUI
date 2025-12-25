namespace FoodOrderMAUI.Utils
{
    public static class Constants
    {
        // Основной адрес API
        public static string ApiBaseUrl = "https://localhost:7224/api/";

        // Для Android эмулятора
        public static string ApiBaseUrlAndroid = "https://10.0.2.2:7224/api/";

        // Для тестирования без SSL (если не работает с https)
        public static string ApiBaseUrlHttp = "http://localhost:7224/api/";
        public static string ApiBaseUrlAndroidHttp = "http://10.0.2.2:7224/api/";

        // Endpoints
        public static string LoginEndpoint = "auth/login";
        public static string RestaurantsEndpoint = "restaurants";
    }
}