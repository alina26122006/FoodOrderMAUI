using FoodOrderMAUI.Models;
using System.Collections.ObjectModel;

namespace FoodOrderMAUI.Services
{
    public class CartService
    {
        private ObservableCollection<CartItem> _cartItems;

        public CartService()
        {
            _cartItems = new ObservableCollection<CartItem>();
        }

        public ObservableCollection<CartItem> GetCartItems()
        {
            return _cartItems;
        }

        public void AddToCart(Dish dish, string restaurantName, int restaurantId)
        {
            var existingItem = _cartItems.FirstOrDefault(item => item.DishId == dish.Id);

            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                _cartItems.Add(new CartItem
                {
                    DishId = dish.Id,
                    Name = dish.Name,
                    Description = dish.Description,
                    Price = dish.Price,
                    Quantity = 1,
                    ImageUrl = GetDishImageUrl(dish.Category),
                    RestaurantId = restaurantId,
                    RestaurantName = restaurantName
                });
            }
        }

        public void RemoveFromCart(int dishId)
        {
            var item = _cartItems.FirstOrDefault(i => i.DishId == dishId);
            if (item != null)
            {
                _cartItems.Remove(item);
            }
        }

        public void UpdateQuantity(int dishId, int quantity)
        {
            var item = _cartItems.FirstOrDefault(i => i.DishId == dishId);
            if (item != null)
            {
                if (quantity <= 0)
                {
                    _cartItems.Remove(item);
                }
                else
                {
                    item.Quantity = quantity;
                }
            }
        }

        public void ClearCart()
        {
            _cartItems.Clear();
        }

        public decimal GetTotalPrice()
        {
            return _cartItems.Sum(item => item.TotalPrice);
        }

        public int GetTotalItems()
        {
            return _cartItems.Sum(item => item.Quantity);
        }

        private string GetDishImageUrl(string category)
        {
            // Используем заглушки или онлайн изображения по категории
            return category.ToLower() switch
            {
                "пицца" => "https://images.unsplash.com/photo-1565299624946-b28f40a0ae38?w=400",
                "бургеры" => "https://images.unsplash.com/photo-1568901346375-23c9450c58cd?w-400",
                "суши" => "https://images.unsplash.com/photo-1579584425555-c3ce17fd4351?w=400",
                "стейки" => "https://images.unsplash.com/photo-1600891964092-4316c288032e?w=400",
                "салаты" => "https://images.unsplash.com/photo-1540420773420-3366772f4999?w=400",
                "супы" => "https://images.unsplash.com/photo-1547592166-23ac45744acd?w=400",
                _ => "https://images.unsplash.com/photo-1565299507177-b0ac66763828?w=400"
            };
        }
    }
}