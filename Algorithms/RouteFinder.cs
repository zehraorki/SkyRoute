using System;
using System.Collections.Generic;
using System.Linq;
using SkyRoute.DataStructures;
using SkyRoute.Models;

namespace SkyRoute.Algorithms;

public class RouteResult
{
    public List<Flight> Flights { get; set; } = new();
    public decimal TotalPrice => Flights.Sum(f => f.Price); 
    public int TotalDurationMinutes => Flights.Sum(f => f.DurationMinutes); 
    public int Stops => Flights.Count > 0 ? Flights.Count - 1 : 0;
    public int VisitedNodes { get; set; }
    public string AlgorithmUsed { get; set; } = string.Empty;
    public bool IsFound => Flights.Count > 0;
}

public class RouteFinder
{
    private readonly FlightGraph _graph;

    public RouteFinder(FlightGraph graph)
    {
        _graph = graph;
    }
    private double CalculateHeuristic(string fromCode, string toCode)
    {
        var fromAirport = _graph.GetAirport(fromCode);
        var toAirport = _graph.GetAirport(toCode);
        if (fromAirport == null || toAirport == null)
            return 0;
        double dx = toAirport.X - fromAirport.X;
        double dy = toAirport.Y - fromAirport.Y;
        return Math.Sqrt(dx * dx + dy * dy);
    }

    public RouteResult FindFewestStops(string startCode, string endCode, HashSet<string>? closedRoutes = null)
    {
        if (startCode.Equals(endCode, StringComparison.OrdinalIgnoreCase))
            return new RouteResult { VisitedNodes = 1, AlgorithmUsed = "BFS" };
        var queue = new CustomQueue<string>();
        var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var parentFlight = new Dictionary<string, Flight>(StringComparer.OrdinalIgnoreCase);
        queue.Enqueue(startCode);
        visited.Add(startCode);
        while (!queue.IsEmpty)
        {
            var current = queue.Dequeue();
            if (current.Equals(endCode, StringComparison.OrdinalIgnoreCase))
                break;
            foreach (var flight in _graph.GetFlightsFrom(current, closedRoutes))
            {
                if (!visited.Contains(flight.ArrivalCode))
                {
                    visited.Add(flight.ArrivalCode);
                    parentFlight[flight.ArrivalCode] = flight;
                    queue.Enqueue(flight.ArrivalCode);
                }
            }
        }

        if (!parentFlight.ContainsKey(endCode))
            {
                return new RouteResult
                {
                    VisitedNodes = visited.Count,
                    AlgorithmUsed = "BFS"
                };
            }

            var routeFlights = new List<Flight>();
            string currentCode = endCode;
            while (!currentCode.Equals(startCode, StringComparison.OrdinalIgnoreCase))
            {
                Flight flight = parentFlight[currentCode];
                routeFlights.Add(flight);
                currentCode = flight.DepartureCode;
            }

            routeFlights.Reverse();

            return new RouteResult
            {
                Flights = routeFlights,
                VisitedNodes = visited.Count,
                AlgorithmUsed = "BFS"
            };
    }
    
    public RouteResult FindOptimalRoute(string startCode, string endCode, string criteria = "duration", HashSet<string>? closedRoutes = null)
    {
        if (startCode.Equals(endCode, StringComparison.OrdinalIgnoreCase))
            return new RouteResult { VisitedNodes = 1, AlgorithmUsed = "Dijkstra" };
        var pq = new CustomMinHeap<string>();
        var distances = new Dictionary<string,double>(StringComparer.OrdinalIgnoreCase);
        var parentFlight = new Dictionary<string,Flight>(StringComparer.OrdinalIgnoreCase);
        var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        distances[startCode] = 0;
        pq.Enqueue(startCode,0);

        while (!pq.IsEmpty)
        {
            string current =  pq.Dequeue();
            if(visited.Contains(current)) continue;
            visited.Add(current);
            if (current.Equals(endCode, StringComparison.OrdinalIgnoreCase)) break;

            foreach (var flight in _graph.GetFlightsFrom(current, closedRoutes))
            {
                double weight = criteria.Equals("price", StringComparison.OrdinalIgnoreCase) 
                    ? (double)flight.Price 
                    : flight.DurationMinutes;
                double newCost = distances[current] + weight;
                if (!distances.ContainsKey(flight.ArrivalCode) || newCost<distances[flight.ArrivalCode])
                {
                 distances[flight.ArrivalCode] = newCost;
                 parentFlight[flight.ArrivalCode] = flight;
                 pq.Enqueue(flight.ArrivalCode,newCost);
                }
            }
        }
        if (!parentFlight.ContainsKey(endCode))
        {
            return new RouteResult
            {
                VisitedNodes = visited.Count,
                AlgorithmUsed = "Dijkstra"
            };
        }

        var routeFlights = new List<Flight>();
        string currentCode = endCode;
        while (!currentCode.Equals(startCode, StringComparison.OrdinalIgnoreCase))
        {
            Flight flight = parentFlight[currentCode];
            routeFlights.Add(flight);
            currentCode = flight.DepartureCode;
        }

        routeFlights.Reverse();

        return new RouteResult
        {
            Flights = routeFlights,
            VisitedNodes = visited.Count,
            AlgorithmUsed = "Dijkstra"
        };
    }

    public RouteResult FindRouteAStar(string startCode, string endCode, HashSet<string>? closedRoutes = null)
    {
        if (startCode.Equals(endCode, StringComparison.OrdinalIgnoreCase))
            return new RouteResult { VisitedNodes = 1, AlgorithmUsed = "A*" };
        var pq = new CustomMinHeap<string>();
        var distances = new Dictionary<string,double>(StringComparer.OrdinalIgnoreCase);
        var parentFlight = new Dictionary<string,Flight>(StringComparer.OrdinalIgnoreCase);
        var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        distances[startCode] = 0;
        pq.Enqueue(startCode,CalculateHeuristic(startCode, endCode));
        
        while (!pq.IsEmpty)
        {
            string current =  pq.Dequeue();
            if(visited.Contains(current)) continue;
            visited.Add(current);
            if (current.Equals(endCode, StringComparison.OrdinalIgnoreCase)) break;

            foreach (var flight in _graph.GetFlightsFrom(current, closedRoutes))
            {
                double weight = flight.DurationMinutes; 
                double newCost = distances[current] + weight;
                if (!distances.ContainsKey(flight.ArrivalCode) || newCost<distances[flight.ArrivalCode])
                {
                 distances[flight.ArrivalCode] = newCost;
                 parentFlight[flight.ArrivalCode] = flight;
                 double fScore = newCost + CalculateHeuristic(flight.ArrivalCode, endCode);
                 pq.Enqueue(flight.ArrivalCode, fScore);
                }
            }
        }
        if (!parentFlight.ContainsKey(endCode))
        {
            return new RouteResult
            {
                VisitedNodes = visited.Count,
                AlgorithmUsed = "A*"
            };
        }

        var routeFlights = new List<Flight>();
        string currentCode = endCode;
        while (!currentCode.Equals(startCode, StringComparison.OrdinalIgnoreCase))
        {
            Flight flight = parentFlight[currentCode];
            routeFlights.Add(flight);
            currentCode = flight.DepartureCode;
        }

        routeFlights.Reverse();

        return new RouteResult
        {
            Flights = routeFlights,
            VisitedNodes = visited.Count,
            AlgorithmUsed = "A*"
        };
        
    }
}