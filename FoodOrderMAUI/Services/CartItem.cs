namespace FoodOrderMAUI.Models
{
    public class CartItem
    {
        public int DishId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public int RestaurantId { get; set; }
        public string RestaurantName { get; set; } = string.Empty;

        public decimal TotalPrice => Price * Quantity;
    }
}