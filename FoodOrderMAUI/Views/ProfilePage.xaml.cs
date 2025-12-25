namespace FoodOrderMAUI.Views
{
    public partial class ProfilePage : ContentPage
    {
        public ProfilePage()
        {
            InitializeComponent();
        }

        private async void OnMyOrdersClicked(object sender, EventArgs e)
        {
            await DisplayAlert("„M„€„y „x„p„{„p„x„", "„U„…„~„{„ˆ„y„‘ „r „‚„p„x„‚„p„q„€„„„{„u", "OK");
        }

        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            await DisplayAlert("„B„„‡„€„t", "„U„…„~„{„ˆ„y„‘ „r„„‡„€„t„p „r „‚„p„x„‚„p„q„€„„„{„u", "OK");
        }
    }
}