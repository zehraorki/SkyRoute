using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SkyRoute.Algorithms;
using SkyRoute.Models;
using SkyRoute.Services;

namespace SkyRoute.Controllers;

public class HomeController : Controller
{
    private readonly FlightDataService _flightService;

    public HomeController(FlightDataService flightService)
    {
        _flightService = flightService;
    }

    public IActionResult Index()
    {
        var model = new HomeViewModel();
        model.Airports = _flightService.Graph.GetAllAirports();
        model.Flights = _flightService.Graph.GetAllFlights();
        return View(model);
    }

    [HttpGet]
    public IActionResult Autocomplete(string prefix)
    {
        if (string.IsNullOrWhiteSpace(prefix)) return Json(new List<Airport>());
        List<Airport> airports = _flightService.AirportTrie.SearchByPrefix(prefix);
        return Json(airports);
    }

    public IActionResult Search(string from, string to, string algorithm = "dijkstra", string sortBy = "price",
        string criteria = "duration", string? closedRoute = null)
    {
        if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(to)) return RedirectToAction("Index");
        from = from.Trim().ToUpperInvariant();
        to = to.Trim().ToUpperInvariant();

        HashSet<string> closedRoutes = new();
        if (!string.IsNullOrWhiteSpace(closedRoute))
        {
            closedRoutes.Add(closedRoute.Trim().ToUpperInvariant());
        }

        var sw = Stopwatch.StartNew();
        RouteResult? primaryResult = algorithm.ToLowerInvariant() switch
        {
            "bfs" => _flightService.RouteFinder.FindFewestStops(from, to, closedRoutes),
            "astar" => _flightService.RouteFinder.FindRouteAStar(from, to, closedRoutes),
            _ => _flightService.RouteFinder.FindOptimalRoute(from, to, criteria, closedRoutes)
        };
        sw.Stop();
        ViewBag.ElapsedMs = sw.ElapsedMilliseconds;
        ViewBag.Criteria = criteria;

        var fastest = _flightService.RouteFinder.FindOptimalRoute(from, to, "duration", closedRoutes);
        var cheapest = _flightService.RouteFinder.FindOptimalRoute(from, to, "price", closedRoutes);
        var fewestStops = _flightService.RouteFinder.FindFewestStops(from, to, closedRoutes);

        var rawAlternatives = new List<RouteResult>();

        void AddIfUnique(RouteResult? r)
        {
            if (r == null || r.Flights == null || r.Flights.Count == 0) return;
            string sig = string.Join("->", r.Flights.Select(f => f.FlightNumber));
            if (!rawAlternatives.Any(x => string.Join("->", x.Flights.Select(f => f.FlightNumber)) == sig))
                rawAlternatives.Add(r);
        }

        AddIfUnique(fastest);
        AddIfUnique(cheapest);
        AddIfUnique(fewestStops);

        var sortedAlternatives = sortBy.ToLowerInvariant() switch
        {
            "duration" => _flightService.Sorter.QuickSort(rawAlternatives,
                (a, b) => a.TotalDurationMinutes.CompareTo(b.TotalDurationMinutes)),
            "departure" => _flightService.Sorter.HeapSort(rawAlternatives,
                (a, b) => a.Flights.First().DepartureTime.CompareTo(b.Flights.First().DepartureTime)),
            _ => _flightService.Sorter.MergeSort(rawAlternatives,
                (a, b) => a.TotalPrice.CompareTo(b.TotalPrice))
        };

        var model = new SearchViewModel
        {
            From = from,
            To = to,
            ClosedRoute = closedRoute,
            SelectedAlgorithm = algorithm,
            SortBy = sortBy,
            Result = primaryResult,
            Alternatives = sortedAlternatives,
            AllAirports = _flightService.Graph.GetAllAirports(),
            AllFlights = _flightService.Graph.GetAllFlights()
        };
        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}