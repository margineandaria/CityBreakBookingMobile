using SQLite;

namespace CityBreakBooking.Models;

public class TripReview
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public string TripTitle { get; set; }
    public string Comment { get; set; }
    public int Rating { get; set; } // De la 1 la 5 stele
    public DateTime CreatedAt { get; set; }
}