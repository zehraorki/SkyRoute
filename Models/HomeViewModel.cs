namespace SkyRoute.Models;

public class HomeViewModel
{
    public List<Airport> Airports { get; set; } = new();
    public List<Flight> Flights { get; set; } = new();

}