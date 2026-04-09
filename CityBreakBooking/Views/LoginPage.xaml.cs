using CityBreakBooking.Data;

namespace CityBreakBooking.Views;

public partial class LoginPage : ContentPage
{
    private readonly Database _dbService = new Database();

    public LoginPage()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        var user = await _dbService.LoginUserAsync(UsernameEntry.Text, PasswordEntry.Text);

        if (user != null)
        {
            await Shell.Current.GoToAsync($"///{nameof(TripsPage)}");
        }
        else
        {
            await DisplayAlert("Login Failed", "Invalid username or password", "Try Again");
        }
    }

    private async void OnGoToRegisterClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new RegisterPage());
    }
}
