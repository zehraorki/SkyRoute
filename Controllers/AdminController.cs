using Microsoft.AspNetCore.Mvc;
using SkyRoute.Models;
using SkyRoute.Services;

namespace SkyRoute.Controllers;

public class AdminController : Controller
{
    private readonly FlightDataService _flightService;
    public AdminController(FlightDataService flightService)
    {
        _flightService = flightService;
    }
    [HttpGet]
    public IActionResult Index(string sortBy = "price",string? searchFlightNumber= null)
    {
        var allFlights = _flightService.Graph.GetAllFlights();
        var sortedFlights = sortBy.Trim().ToLowerInvariant() == "duration"
        ? _flightService.Sorter.QuickSort(allFlights, "duration")
            :_flightService.Sorter.MergeSort(allFlights, "price");
        Flight? searchedFlight = null;
        if (!string.IsNullOrWhiteSpace(searchFlightNumber))
        {
            var sortedByNumber = _flightService.Sorter.MergeSort(allFlights, "airline");
            searchedFlight = _flightService.Searcher.BinarySearchByFlightNumber(sortedByNumber, searchFlightNumber);
            if (searchedFlight == null)
                TempData["Error"] = $"{searchFlightNumber.Trim().ToUpperInvariant()} numaralı uçuş bulunamadı.";
        }
        int waitlistTotal;
        lock (_flightService.SyncRoot)
        {
            waitlistTotal = _flightService.FlightWaitlists.Values.Sum(q => q.Count);
        }

        ViewBag.SortBy = sortBy;
        ViewBag.SearchFlightNumber = searchFlightNumber;
        ViewBag.SearchedFlight = searchedFlight;
        ViewBag.Airports = _flightService.Graph.GetAllAirports();
        ViewBag.AvlCount = _flightService.TicketTree.Count;
        ViewBag.AvlRootPnr = _flightService.TicketTree.Root?.Data.PnrCode ?? "Boş";
        ViewBag.AvlRoot = _flightService.TicketTree.Root;
        ViewBag.WaitlistTotal = waitlistTotal;

        return View(sortedFlights);
    }
   [HttpPost]
    public IActionResult AddFlight(string flightNumber, string departureCode, string arrivalCode, decimal price,
        int durationMinutes, DateTime departureTime, int totalSeats)
    {
        if (string.IsNullOrWhiteSpace(flightNumber) ||
            string.IsNullOrWhiteSpace(departureCode) ||
            string.IsNullOrWhiteSpace(arrivalCode) ||
            price <= 0 ||
            durationMinutes <= 0 ||
            totalSeats <= 0 ||
            departureTime == default)
        {
            TempData["Error"] = "Lütfen tüm uçuş bilgilerini eksiksiz girin.";
            return RedirectToAction("Index");
        }

        string normFlightNo = flightNumber.Trim().ToUpperInvariant();
        string normDep = departureCode.Trim().ToUpperInvariant();
        string normArr = arrivalCode.Trim().ToUpperInvariant();

        if (normDep == normArr)
        {
            TempData["Error"] = "Kalkış ve varış havalimanı aynı olamaz.";
            return RedirectToAction("Index");
        }

        lock (_flightService.SyncRoot)
        {
            if (_flightService.Graph.GetAirport(normDep) == null || _flightService.Graph.GetAirport(normArr) == null)
            {
                TempData["Error"] = "Kalkış veya varış havalimanı sistemde kayıtlı değil!";
                return RedirectToAction("Index");
            }

            if (_flightService.Graph.GetAllFlights().Any(f => f.FlightNumber.Equals(normFlightNo, StringComparison.OrdinalIgnoreCase)))
            {
                TempData["Error"] = $"{normFlightNo} uçuş numarası zaten sistemde mevcut!";
                return RedirectToAction("Index");
            }

            var newFlight = new Flight
            {
                FlightNumber = normFlightNo,
                DepartureCode = normDep,
                ArrivalCode = normArr,
                Price = price,
                DurationMinutes = durationMinutes,
                DepartureTime = departureTime,
                TotalSeats = totalSeats,
                SeatMap = new bool[totalSeats]
            };

            _flightService.Graph.AddFlight(newFlight);
            _flightService.SaveToJson();
        }

        TempData["Success"] = $"{normFlightNo} seferi başarıyla eklendi!";
        return RedirectToAction("Index");
    }
    [HttpPost]
    public IActionResult AddAirport(string code, string city, string name, string country, double latitude, double longitude)
    {
        if (string.IsNullOrWhiteSpace(code) ||
            string.IsNullOrWhiteSpace(city) ||
            string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(country))
        {
            TempData["Error"] = "Havalimanı bilgileri eksik!";
            return RedirectToAction("Index");
        }

        if (latitude < -90 || latitude > 90 || longitude < -180 || longitude > 180)
        {
            TempData["Error"] = "Enlem (-90..90) veya boylam (-180..180) değerleri geçersiz!";
            return RedirectToAction("Index");
        }

        string normCode = code.Trim().ToUpperInvariant();

        lock (_flightService.SyncRoot)
        {
            if (_flightService.Graph.GetAirport(normCode) != null)
            {
                TempData["Error"] = $"{normCode} kodlu havalimanı zaten kayıtlı!";
                return RedirectToAction("Index");
            }

            var newAirport = new Airport
            {
                Code = normCode,
                City = city.Trim(),
                Name = name.Trim(),
                Country = country.Trim(),
                Latitude = latitude,
                Longitude = longitude
            };

            _flightService.Graph.AddAirport(newAirport);
            _flightService.AirportTrie.InsertAirport(newAirport);
            _flightService.SaveToJson();
        }

        TempData["Success"] = $"{normCode} havalimanı eklendi!";
        return RedirectToAction("Index");
    }
}