namespace FoodOrderMAUI.Views
{
    public partial class MenuPage : ContentPage
    {
        public MenuPage(int restaurantId)
        {
            InitializeComponent();
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}