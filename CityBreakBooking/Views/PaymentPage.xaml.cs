using CityBreakBooking.Models;
using CityBreakBooking.Data;

namespace CityBreakBooking.Views;

[QueryProperty(nameof(CurrentReservation), "Reservation")]
public partial class PaymentPage : ContentPage
{
    private readonly Database _dbService = new Database();
    private Reservation _currentReservation;

    public Reservation CurrentReservation
    {
        get => _currentReservation;
        set { _currentReservation = value; BindingContext = _currentReservation; }
    }

    public PaymentPage() { InitializeComponent(); }

    private async void OnCompletePaymentClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(CardNumber.Text) || CardNumber.Text.Length < 16)
        {
            await DisplayAlert("Error", "Invalid card information", "OK");
            return;
        }

        CurrentReservation.Status = "Paid";
        await _dbService.UpdateReservationAsync(CurrentReservation);
        
        await DisplayAlert("Success", "Payment confirmed!", "OK");
        await Shell.Current.GoToAsync("..");
    }
}