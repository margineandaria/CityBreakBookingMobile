using CityBreakBooking.Models;
using CityBreakBooking.Data;
using Plugin.LocalNotification;

namespace CityBreakBooking.Views;

[QueryProperty(nameof(CurrentTrip), "Trip")]
public partial class TripDetailsPage : ContentPage
{
    private readonly Database _dbService = new Database();
    private Trip _currentTrip;

    public Trip CurrentTrip
    {
        get => _currentTrip;
        set { _currentTrip = value; BindingContext = value; OnPropertyChanged(); }
    }

    public TripDetailsPage()
    {
        InitializeComponent();
    }
    private async void OnConfirmBookingClicked(object sender, EventArgs e)
    {
        try 
        {
            if (CurrentTrip == null || !int.TryParse(PersonsEntry.Text, out int nrPers) || nrPers <= 0)
            {
                await DisplayAlert("Error", "Please enter a valid number of guests.", "OK");
                return;
            }

            var newRes = new Reservation
            {
                TripId = CurrentTrip.Id,
                TripTitle = CurrentTrip.Title,
                TripStartDate = CurrentTrip.StartDate,
                NumberOfPersons = nrPers,
                Status = "Pending"
            };
            await _dbService.SaveReservationAsync(newRes);

            var notifyTime = CurrentTrip.StartDate.AddDays(-7);

            if (notifyTime <= DateTime.Now)
            {
                notifyTime = DateTime.Now.AddSeconds(10);
            }

            var request = new NotificationRequest
            {
                NotificationId = newRes.TripId,
                Title = "Pack your bags! ✈️",
                Description = $"Your trip to {CurrentTrip.Title} starts in 7 days!",
                BadgeNumber = 1,
                Schedule = { NotifyTime = notifyTime }
            };

            await LocalNotificationCenter.Current.Show(request);

            await DisplayAlert("Success", "Booking confirmed !", "OK");
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Notification Error", ex.Message, "OK");
        }
    }
    
}