using GeorgiuLigiaLab7.Models;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices.Sensors;
using Plugin.LocalNotification;

namespace GeorgiuLigiaLab7;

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

        if (shop == null || string.IsNullOrWhiteSpace(shop.Adress))
            return;

        // ----- WINDOWS MACHINE -----
        if (DeviceInfo.Platform == DevicePlatform.WinUI)
        {
            string url = "https://www.google.com/maps/search/?api=1&query=" +
                         Uri.EscapeDataString(shop.Adress);

            await Launcher.OpenAsync(url);
            return;
        }

        // ----- ANDROID / iOS -----
        var locations = await Geocoding.GetLocationsAsync(shop.Adress);

        if (locations == null || !locations.Any())
            return;

        var shoplocation = locations.FirstOrDefault();

        var myLocation = await Geolocation.GetLocationAsync();

        var distance = myLocation.CalculateDistance(shoplocation, DistanceUnits.Kilometers);

        if (distance < 5)
        {
            var request = new NotificationRequest
            {
                Title = "Ai de facut cumparaturi in apropiere!",
                Description = shop.Adress,
                Schedule = new NotificationRequestSchedule
                {
                    NotifyTime = DateTime.Now.AddSeconds(1)
                }
            };

            LocalNotificationCenter.Current.Show(request);
        }

        var options = new MapLaunchOptions
        {
            Name = "Magazinul meu preferat"
        };

        await Map.OpenAsync(shoplocation, options);
    }
}
