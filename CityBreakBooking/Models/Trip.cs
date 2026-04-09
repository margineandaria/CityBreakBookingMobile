namespace CityBreakBooking.Models;
using SQLite;
public class Trip
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public string Title { get; set; }
    public string ImageUrl { get; set; }
    public decimal PricePerPerson { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int DestinationId { get; set; }
}