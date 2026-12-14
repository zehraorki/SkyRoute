using SkyRoute.Algorithms;

namespace SkyRoute.Models;

public class SearchViewModel
{
    public string From  { get; set; } =  string.Empty;
    public string To { get; set; } =   string.Empty;
    public string SelectedAlgorithm { get; set; } = "dijkstra";
    public string SortBy { get; set; } = "price";
    public string? ClosedRoute { get; set; }
    public RouteResult? Result { get; set; }
    public List<Airport> AllAirports { get; set; } = new();
    public List<Flight> AllFlights { get; set; } = new();
    public List<RouteResult> Alternatives { get; set; } = new();



}