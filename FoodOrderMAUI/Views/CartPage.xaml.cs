namespace FoodOrderMAUI.Views
{
    public partial class CartPage : ContentPage
    {
        public CartPage()
        {
            InitializeComponent();
        }

        private async void OnGoToRestaurantsClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//restaurants");
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//home");
        }
    }
}