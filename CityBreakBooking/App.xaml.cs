using Plugin.LocalNotification;

namespace CityBreakBooking;

public partial class App
{
    public App()
    {
        InitializeComponent();
        MainPage = new AppShell();
        
        _ = CheckAndRequestPermission();
    }

    private async Task CheckAndRequestPermission()
    {
        if (await LocalNotificationCenter.Current.AreNotificationsEnabled() == false)
        {
            await LocalNotificationCenter.Current.RequestNotificationPermission();
        }
    }
}