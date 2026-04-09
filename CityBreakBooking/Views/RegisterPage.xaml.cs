using System.Text.RegularExpressions;
using CityBreakBooking.Models;
using CityBreakBooking.Data;

namespace CityBreakBooking.Views;

public partial class RegisterPage : ContentPage
{
    private readonly Database _dbService = new Database();

    public RegisterPage()
    {
        InitializeComponent();
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        string username = UsernameEntry.Text?.Trim();
        string email = EmailEntry.Text?.Trim();
        string password = PasswordEntry.Text;

        if (string.IsNullOrWhiteSpace(username) || 
            string.IsNullOrWhiteSpace(email) || 
            string.IsNullOrWhiteSpace(password))
        {
            await DisplayAlert("Error", "Please fill in all fields", "OK");
            return;
        }

        string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        if (!Regex.IsMatch(email, emailPattern))
        {
            await DisplayAlert("Error", "Please enter a valid email address", "OK");
            return;
        }

        if (username.Length < 3)
        {
            await DisplayAlert("Error", "Username must be at least 3 characters long", "OK");
            return;
        }

        var user = new User 
        { 
            Username = username, 
            Email = email, 
            Password = password 
        };

        await _dbService.RegisterUserAsync(user);
        await DisplayAlert("Success", "Account created! You can now login.", "OK");
        await Navigation.PopAsync();
    }

    private async void OnBackToLoginClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}