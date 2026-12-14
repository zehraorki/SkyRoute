using SkyRoute.Models;

namespace SkyRoute.DataStructures;
/*
 Havalimanlarını düğüm, uçuş seferlerini ise 
 yönlü kenar olarak Komşuluk Listesi yapısında saklayan graf veri yapısıdır
 */
public class FlightGraph
{
    private readonly Dictionary<string,Airport> _airports = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string,List<Flight>> _adjacencyList = new (StringComparer.OrdinalIgnoreCase);
    public int AirportCount => _airports.Count;
    public int RouteCount => _adjacencyList.Values.Sum(flights => flights.Count);
    
    public void AddAirport(Airport airport)
    {
        if (airport == null || string.IsNullOrWhiteSpace(airport.Code)) return;

        string code = airport.Code.Trim().ToUpperInvariant();

        if (!_airports.ContainsKey(code))
        {
            _airports[code] = airport;
            _adjacencyList[code] = new List<Flight>();
        }
    }
    
    public void AddFlight(Flight flight)
    {
        if (flight == null || string.IsNullOrWhiteSpace(flight.DepartureCode)) return;

        string departure = flight.DepartureCode.Trim().ToUpperInvariant();

        if (!_adjacencyList.ContainsKey(departure))
        {
            _adjacencyList[departure] = new List<Flight>();
        }

        _adjacencyList[departure].Add(flight);
    }
    
    public List<Flight> GetFlightsFrom(string airportCode, HashSet<string>? closedRoutes = null)
    {
        if (string.IsNullOrWhiteSpace(airportCode)) return new List<Flight>();

        string code = airportCode.Trim().ToUpperInvariant();

        if (!_adjacencyList.TryGetValue(code, out var flights))
        {
            return new List<Flight>();
        }

        if (closedRoutes == null || closedRoutes.Count == 0)
        {
            return flights;
        }

        return flights
            .Where(f => !closedRoutes.Contains($"{f.DepartureCode.ToUpperInvariant()}-{f.ArrivalCode.ToUpperInvariant()}"))
            .ToList();
    } 
    
    public Airport? GetAirport(string airportCode)
    {
        if (string.IsNullOrWhiteSpace(airportCode)) return null;
        _airports.TryGetValue(airportCode.Trim(), out var airport);
        return airport;
    }

    public List<Airport> GetAllAirports() => _airports.Values.ToList();

    public List<Flight> GetAllFlights() => _adjacencyList.Values.SelectMany(f => f).ToList();

    public void Clear()
    {
        _airports.Clear();
        _adjacencyList.Clear();
    }
}
