using System.Collections.ObjectModel;
using CityBreakBooking.Models;
using CityBreakBooking.Data;

namespace CityBreakBooking.Views;

public partial class ReservationsPage : ContentPage
{
    private readonly Database _dbService = new Database();
    public ObservableCollection<Reservation> MyReservations { get; set; } = new ObservableCollection<Reservation>();

    public ReservationsPage()
    {
        InitializeComponent();
        ReservationsCollection.ItemsSource = MyReservations;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await RefreshList();
    }

    private async Task RefreshList()
    {
        var data = await _dbService.GetReservationsAsync();
        MyReservations.Clear();
        foreach (var item in data)
        {
            MyReservations.Add(item);
        }
    }

    private async void OnPayClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var reservation = (Reservation)button.BindingContext;

        if (reservation == null || reservation.Status == "Paid") return;

        var parameters = new Dictionary<string, object> { { "Reservation", reservation } };
        await Shell.Current.GoToAsync("PaymentPage", parameters);
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var reservation = (Reservation)button.BindingContext;

        if (reservation == null) return;

        bool confirm = await DisplayAlert("Delete", "Permanently remove this booking?", "Yes", "No");

        if (confirm)
        {
            await _dbService.DeleteReservationAsync(reservation);
            await RefreshList();
        }
    }
}