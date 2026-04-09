using System.Collections.ObjectModel;
using CityBreakBooking.Models;

namespace CityBreakBooking.Views;

public partial class TripsPage : ContentPage
{
    public ObservableCollection<Trip> TripList { get; set; } = new ObservableCollection<Trip>();

    public TripsPage()
    {
        InitializeComponent();
        LoadTripData();
        TripsCollection.ItemsSource = TripList;
    }

    private void LoadTripData()
    {
        TripList.Clear();

        TripList.Add(new Trip 
        { 
            Id = 1, 
            Title = "Romantic Paris Weekend", 
            PricePerPerson = 450.00m, 
            ImageUrl = "https://images.squarespace-cdn.com/content/v1/5b3fe49df8370a3a890259e8/1c8594cb-c1c5-4140-a2b7-807ed68f6d34/View-From-MUN-Restaurant-Paris%2CFrance_TheWeithouse.jpg",
            StartDate = new DateTime(2026, 1, 22),
            EndDate = new DateTime(2026, 1, 26)
        });

        TripList.Add(new Trip 
        { 
            Id = 2, 
            Title = "Rome History Tour", 
            PricePerPerson = 320.00m, 
            ImageUrl = "https://media.timeout.com/images/105171647/750/562/image.jpg",
            StartDate = new DateTime(2026, 1, 18),
            EndDate = new DateTime(2026, 1, 23)
        });

        TripList.Add(new Trip 
        { 
            Id = 3, 
            Title = "Barcelona City Break", 
            PricePerPerson = 380.00m, 
            ImageUrl = "https://www.royalcaribbean.com/media-assets/pmc/content/dam/shore-x/barcelona-bcn/br05-barcelona-city-and-city-center-transfer/stock-photo-view-of-barcelona-from-the-park-at-sunrise-734963035.jpg?w=1920",
            StartDate = new DateTime(2026, 2, 5),
            EndDate = new DateTime(2026, 2, 8)
        });

        TripList.Add(new Trip 
        { 
            Id = 4, 
            Title = "Vienna Classical Escape", 
            PricePerPerson = 430.00m, 
            ImageUrl = "https://viennawelcomecard.at/res/storage/7u47qsav3g422n42.jpg",
            StartDate = new DateTime(2026, 2, 20),
            EndDate = new DateTime(2026, 2, 23)
        });

        TripList.Add(new Trip 
        { 
            Id = 5, 
            Title = "Prague Old Town Trip", 
            PricePerPerson = 390.00m, 
            ImageUrl = "https://onegirlwholeworld.com/wp-content/uploads/2023/12/prague_winter_IMG_1328.jpg",
            StartDate = new DateTime(2026, 3, 15),
            EndDate = new DateTime(2026, 3, 18)
        });

        TripList.Add(new Trip 
        { 
            Id = 6, 
            Title = "Amsterdam Spring Tour", 
            PricePerPerson = 500.00m, 
            ImageUrl = "https://dynamic-media-cdn.tripadvisor.com/media/photo-o/1c/e5/59/5e/caption.jpg?w=500&h=400&s=1",
            StartDate = new DateTime(2026, 4, 10),
            EndDate = new DateTime(2026, 4, 14)
        });

        TripList.Add(new Trip 
        { 
            Id = 7, 
            Title = "Lisbon Coastal Break", 
            PricePerPerson = 470.00m, 
            ImageUrl = "https://cdn2.civitatis.com/portugal/lisboa/guia/lisbon-tram-seo.jpg",
            StartDate = new DateTime(2026, 1, 12),
            EndDate = new DateTime(2026, 1, 18)
        });

        TripList.Add(new Trip 
        { 
            Id = 8, 
            Title = "Budapest Thermal Escape", 
            PricePerPerson = 410.00m, 
            ImageUrl = "https://static4.libertatea.ro/wp-content/uploads/2022/08/locuri-de-vizitat-in-budapesta.jpeg",
            StartDate = new DateTime(2026, 3, 25),
            EndDate = new DateTime(2026, 3, 28)
        });

        TripList.Add(new Trip 
        { 
            Id = 9, 
            Title = "Berlin Urban Experience", 
            PricePerPerson = 490.00m, 
            ImageUrl = "https://www.frasershospitality.com/en/locations/germany/berlin/capri-by-fraser-berlin/city-guide/berlin-travel-guide/_jcr_content/root/container/column_controller_2068050587/column-1-wrapper/image_1207548571_cop.coreimg.jpeg/1714398416309/berlin-skyline.jpeg",
            StartDate = new DateTime(2026, 4, 20),
            EndDate = new DateTime(2026, 4, 24)
        });
    }
    
    private async void OnViewDetailsClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        if (button.BindingContext is Trip selectedTrip)
        {
            var navigationParameter = new Dictionary<string, object>
            {
                { "Trip", selectedTrip }
            };
            await Shell.Current.GoToAsync(nameof(TripDetailsPage), navigationParameter);
        }
    }
    
}