namespace CityBreakBooking.Models;
using SQLite;
public class Reservation
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public int TripId { get; set; }
    public string TripTitle { get; set; }
    public DateTime TripStartDate { get; set; } 
    public int NumberOfPersons { get; set; }
    public string Status { get; set; }
}