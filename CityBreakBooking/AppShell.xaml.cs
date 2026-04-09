namespace CityBreakBooking;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        
        Routing.RegisterRoute(nameof(Views.PaymentPage), typeof(Views.PaymentPage));
        
        Routing.RegisterRoute(nameof(Views.RegisterPage), typeof(Views.RegisterPage));
        Routing.RegisterRoute(nameof(Views.TripDetailsPage), typeof(Views.TripDetailsPage));
    }
}