namespace FoodOrderMAUI.Views
{
    public partial class HomePage : ContentPage
    {
        public HomePage()
        {
            InitializeComponent();
        }

        private async void OnRestaurantsClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//restaurants");
        }

        private async void OnMyOrdersClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//orders");
        }

        private async void OnCartClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//cart");
        }

        private async void OnProfileClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//profile");
        }
    }
}