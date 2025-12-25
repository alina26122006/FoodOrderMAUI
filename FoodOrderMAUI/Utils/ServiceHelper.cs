using FoodOrderMAUI.Services;

namespace FoodOrderMAUI.Utils
{
    public static class ServiceHelper
    {
        public static CartService CartService { get; } = new CartService();
    }
}