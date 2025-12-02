using PopRalucaLab7.Models;

namespace PopRalucaLab7;

public partial class ShopPage : ContentPage
{
    public ShopPage()
    {
        InitializeComponent();
    }
    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        await App.Database.SaveShopAsync(shop);
        await Navigation.PopAsync();
    }
    async void OnShowMapButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        var address = shop.Adress;

        var locations = await Geocoding.GetLocationsAsync(address);
        var shopLocation = locations?.FirstOrDefault();

        if (shopLocation == null)
        {
            await DisplayAlert("Error", "Nu am putut găsi locația magazinului.", "OK");
            return;
        }

        var myLocation = await Geolocation.GetLocationAsync(
            new GeolocationRequest(GeolocationAccuracy.Medium)
        );

        if (myLocation == null)
        {
            await DisplayAlert("Error", "Nu pot obține locația curentă.", "OK");
            return;
        }

        double distance = myLocation.CalculateDistance(shopLocation, DistanceUnits.Kilometers);

        if (distance < 5)
        {
            await DisplayAlert(
             "Ai de facut cumparaturi in apropiere!",
             address,
             "Ok");
        }

        var options = new MapLaunchOptions { Name = shop.ShopName };
        await Map.OpenAsync(shopLocation, options);
    }
    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;

        if (shop.ID == 0)
        {
            await DisplayAlert("Warning", "Cannot delete an unsaved shop.", "OK");
            return;
        }

        bool answer = await DisplayAlert(
            "Confirmare",
            $"Sigur vrei să ștergi magazinul:\n{shop.ShopName}?",
            "Da", "Nu");

        if (answer)
        {
            await App.Database.DeleteShopAsync(shop);
            await Navigation.PopAsync();
        }
    }


}