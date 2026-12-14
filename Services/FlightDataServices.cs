using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Hosting;
using SkyRoute.Models;
using SkyRoute.DataStructures;
using SkyRoute.Algorithms;

namespace SkyRoute.Services;

public class FlightDataService
{
    public FlightGraph Graph { get; } = new();
    public AirportTrie AirportTrie { get; } = new();
    public TicketAvlTree TicketTree { get; } = new();
    public CustomStack<Reservation> UndoStack { get; } = new();
    public CustomStack<Reservation> RedoStack { get; } = new();
    public CustomQueue<Reservation> WaitlistQueue { get; } = new();
    public object SyncRoot { get; } = new();
    private int _pnrCounter = 1000;
    private int _ticketCounter = 5000;
    private class PersistenceDto
    {
        public List<Airport> Airports { get; set; } = new();
        public List<Flight> Flights { get; set; } = new();
        public List<TicketDto> Tickets { get; set; } = new();
    }
    private class TicketDto
    {
        public string TicketNumber { get; set; } = string.Empty;
        public string PnrCode { get; set; } = string.Empty;
        public string PassengerId { get; set; } = string.Empty;
        public List<string> SeatNumbers { get; set; } = new();
        public List<string> FlightNumbers { get; set; } = new();
        public decimal TotalPrice { get; set; }
        public DateTime IssuedDate { get; set; }
    }
    public void SaveToJson()
    {
        lock (SyncRoot)
        {
            var dto = new PersistenceDto
            {
                Airports = Graph.GetAllAirports(),
                Flights = Graph.GetAllFlights(),
                Tickets = TicketTree.GetAllTickets().Select(t => new TicketDto
                {
                    TicketNumber = t.TicketNumber,
                    PnrCode = t.PnrCode,
                    PassengerId = t.Passenger?.NationalId ?? string.Empty,
                    SeatNumbers = t.SeatNumbers,
                    FlightNumbers = t.Flights.Select(f => f.FlightNumber).ToList(),
                    TotalPrice = t.TotalPrice,
                    IssuedDate = t.IssuedDate
                }).ToList()
            };

            var json = System.Text.Json.JsonSerializer.Serialize(dto,
                new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_dataFilePath, json);
        }
    }
    public bool LoadFromJson()
    {
        if (!File.Exists(_dataFilePath)) return false;
        var json = File.ReadAllText(_dataFilePath);
        var dto = System.Text.Json.JsonSerializer.Deserialize<PersistenceDto>(json);
        if (dto == null || dto.Airports.Count == 0) return false;

        foreach (var a in dto.Airports)
        {
            Graph.AddAirport(a);
            AirportTrie.InsertAirport(a);
        }

        var flightMap = new Dictionary<string, Flight>(StringComparer.OrdinalIgnoreCase);
        foreach (var f in dto.Flights)
        {
            Graph.AddFlight(f);
            flightMap[f.FlightNumber] = f;
        }

        int maxPnr = 1000;
        int maxTkt = 5000;
        foreach (var t in dto.Tickets)
        {
            if (t.PnrCode.StartsWith("PNR") && int.TryParse(t.PnrCode[3..], out int pNum) && pNum > maxPnr)
                maxPnr = pNum;
            if (t.TicketNumber.StartsWith("TKT") && int.TryParse(t.TicketNumber[3..], out int tNum) && tNum > maxTkt)
                maxTkt = tNum;

            var resolvedFlights = t.FlightNumbers
                .Where(fn => flightMap.ContainsKey(fn))
                .Select(fn => flightMap[fn])
                .ToList();

            TicketTree.Insert(new Ticket
            {
                TicketNumber = t.TicketNumber,
                PnrCode = t.PnrCode,
                Passenger = new Passenger { NationalId = t.PassengerId },
                SeatNumbers = t.SeatNumbers,
                Flights = resolvedFlights,
                TotalPrice = t.TotalPrice,
                IssuedDate = t.IssuedDate
            });
        }

        _pnrCounter = maxPnr;
        _ticketCounter = maxTkt;
        return true;
    }
    private readonly string _dataFilePath;

    public FlightDataService(IWebHostEnvironment env)
    {
        string dataDir = Path.Combine(env.ContentRootPath, "Data");
        Directory.CreateDirectory(dataDir);
        _dataFilePath = Path.Combine(dataDir, "skyroute_data.json");

        RouteFinder = new RouteFinder(Graph);
        if (!LoadFromJson())
        {
            SeedData();
            SaveToJson();
        }
    }
    public string GenerateNextPnr() => $"PNR{System.Threading.Interlocked.Increment(ref _pnrCounter)}";
    public string GenerateNextTicketNumber() => $"TKT{System.Threading.Interlocked.Increment(ref _ticketCounter)}";
    public RouteFinder RouteFinder { get; }
    public FlightSorter Sorter { get; } = new();
    public FlightSearcher Searcher { get; } = new();
    private void SeedData()
    {
        var airports = new List<Airport>
        {
            new("IST", "Istanbul", "Istanbul Airport", "Turkey", 41.2753, 28.7519),
            new("SAW", "Istanbul", "Sabiha Gokcen Airport", "Turkey", 40.8986, 29.3092),
            new("ESB", "Ankara", "Esenboga Airport", "Turkey", 40.1281, 32.9951),
            new("ADB", "Izmir", "Adnan Menderes Airport", "Turkey", 38.2924, 27.1570),
            new("AYT", "Antalya", "Antalya Airport", "Turkey", 36.8987, 30.8005),
            new("TZX", "Trabzon", "Trabzon Airport", "Turkey", 40.9951, 39.7897),
            new("LHR", "London", "Heathrow Airport", "United Kingdom", 51.4700, -0.4543),
            new("FRA", "Frankfurt", "Frankfurt Airport", "Germany", 50.0379, 8.5622),
            new("JFK", "New York", "John F. Kennedy Airport", "USA", 40.6413, -73.7781)
        };

        foreach (var airport in airports)
        {
            Graph.AddAirport(airport);
            AirportTrie.InsertAirport(airport);
        }

        var baseDate = DateTime.Today.AddDays(1);

        var flights = new List<Flight>
        {
            new("TK101", "IST", "ESB", 1450m, 65, baseDate.AddHours(8), 30, new bool[30]),
            new("TK102", "ESB", "IST", 1400m, 65, baseDate.AddHours(11), 30, new bool[30]),
            new("PC201", "SAW", "ADB", 1250m, 70, baseDate.AddHours(9).AddMinutes(30), 30, new bool[30]),
            new("TK205", "IST", "ADB", 1650m, 70, baseDate.AddHours(10), 30, new bool[30]),
            new("PC304", "ESB", "AYT", 1350m, 65, baseDate.AddHours(10).AddMinutes(30), 30, new bool[30]),
            new("TK401", "IST", "TZX", 1900m, 105, baseDate.AddHours(13), 30, new bool[30]),
            new("TK501", "IST", "LHR", 8500m, 245, baseDate.AddHours(14), 30, new bool[30]),
            new("LH601", "IST", "FRA", 7200m, 195, baseDate.AddHours(15), 30, new bool[30]),
            new("LH602", "FRA", "LHR", 4100m, 95, baseDate.AddHours(19), 30, new bool[30]),
            new("TK701", "IST", "JFK", 21500m, 660, baseDate.AddHours(16), 30, new bool[30]),
            new("BA801", "LHR", "JFK", 14800m, 475, baseDate.AddHours(20), 30, new bool[30]),
            new("TK103", "ESB", "SAW", 1300m, 60, baseDate.AddHours(9), 30, new bool[30]),
            new("PC402", "SAW", "TZX", 1600m, 100, baseDate.AddHours(12), 30, new bool[30]),
            new("TK206", "ADB", "IST", 1600m, 70, baseDate.AddHours(9), 30, new bool[30]),
            new("LH603", "FRA", "JFK", 11500m, 510, baseDate.AddHours(20), 30, new bool[30]),
            new("TK502", "LHR", "IST", 8400m, 250, baseDate.AddHours(19), 30, new bool[30]),
            new("TK302", "AYT", "IST", 1800m, 80, baseDate.AddHours(15), 30, new bool[30]),
            new("TK999", "IST", "AYT", 1950m, 80, baseDate.AddHours(17), 3, new bool[3])
        };

        

        foreach (var flight in flights)
        {
            Graph.AddFlight(flight);
        }
    }
    public Dictionary<string, CustomQueue<Reservation>> FlightWaitlists { get; } =
        new(StringComparer.OrdinalIgnoreCase);
    public CustomQueue<Reservation> GetWaitlist(string flightNumber)
    {
        string key = flightNumber.Trim().ToUpperInvariant();
        if (!FlightWaitlists.ContainsKey(key))
        {
            FlightWaitlists[key] = new CustomQueue<Reservation>();
        }

        return FlightWaitlists[key];
    }
}