using FoodOrderMAUI.Models;
using FoodOrderMAUI.Services;
using System.Collections.ObjectModel;

namespace FoodOrderMAUI.Views
{
    public partial class RestaurantsPage : ContentPage
    {
        private ApiService _apiService;
        private ObservableCollection<Restaurant> _restaurants;
        private ObservableCollection<Restaurant> _filteredRestaurants;

        public RestaurantsPage()
        {
            InitializeComponent();
            _apiService = new ApiService();
            _restaurants = new ObservableCollection<Restaurant>();
            _filteredRestaurants = new ObservableCollection<Restaurant>();

            LoadRestaurants();
        }

        private async void LoadRestaurants()
        {
            try
            {
                LoadingIndicator.IsVisible = true;
                ErrorLabel.IsVisible = false;

                // ÑHÑtÑuÑÉÑé ÑqÑÖÑtÑuÑÑ ÑxÑpÑsÑÇÑÖÑxÑ{Ñp ÑyÑx API
                // ÑPÑÄÑ{Ñp ÑyÑÉÑÅÑÄÑ|ÑéÑxÑÖÑuÑ} ÑÑÑuÑÉÑÑÑÄÑrÑçÑu ÑtÑpÑ~Ñ~ÑçÑu
                await Task.Delay(1000); // ÑIÑ}ÑyÑÑÑpÑàÑyÑë ÑxÑpÑsÑÇÑÖÑxÑ{Ñy

                // ÑSÑuÑÉÑÑÑÄÑrÑçÑu ÑtÑpÑ~Ñ~ÑçÑu
                _restaurants.Clear();
                _restaurants.Add(new Restaurant
                {
                    Id = 1,
                    Name = "Pizza Palace",
                    Address = "ÑÖÑ|. ÑWÑuÑ~ÑÑÑÇÑpÑ|ÑéÑ~ÑpÑë, 1",
                    Phone = "+7-777-111-1111"
                });
                _restaurants.Add(new Restaurant
                {
                    Id = 2,
                    Name = "Burger House",
                    Address = "ÑÖÑ|. ÑCÑpÑsÑpÑÇÑyÑ~Ñp, 15",
                    Phone = "+7-777-222-2222"
                });

                UpdateRestaurantsList();
            }
            catch (Exception ex)
            {
                ErrorLabel.Text = $"ÑOÑäÑyÑqÑ{Ñp: {ex.Message}";
                ErrorLabel.IsVisible = true;
            }
            finally
            {
                LoadingIndicator.IsVisible = false;
            }
        }

        private void UpdateRestaurantsList()
        {
            RestaurantsCollection.ItemsSource = _restaurants;
        }

        private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
        {
            var searchText = e.NewTextValue?.ToLower() ?? "";

            if (string.IsNullOrWhiteSpace(searchText))
            {
                UpdateRestaurantsList();
                return;
            }

            var filtered = _restaurants
                .Where(r => r.Name.ToLower().Contains(searchText) ||
                           r.Address.ToLower().Contains(searchText))
                .ToList();

            RestaurantsCollection.ItemsSource = filtered;
        }

        private async void OnRestaurantSelected(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is Restaurant selectedRestaurant)
            {
                await DisplayAlert("ÑQÑuÑÉÑÑÑÄÑÇÑpÑ~",
                    $"ÑBÑçÑqÑÇÑpÑ~: {selectedRestaurant.Name}\nÑ@ÑtÑÇÑuÑÉ: {selectedRestaurant.Address}",
                    "OK");
                RestaurantsCollection.SelectedItem = null;
            }
        }

        private async void OnMenuClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is Restaurant restaurant)
            {
                await Navigation.PushAsync(new MenuPage(restaurant.Id));
            }
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//home");
        }
    }
}