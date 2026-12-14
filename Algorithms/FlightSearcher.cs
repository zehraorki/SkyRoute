using System;
using System.Collections.Generic;
using SkyRoute.Models;
namespace SkyRoute.Algorithms;

public class FlightSearcher
{
    public Flight? BinarySearchByFlightNumber(List<Flight> sortedFlights, string targetFlightNumber)
    {
        if (sortedFlights == null || targetFlightNumber == null) return null;
        targetFlightNumber = targetFlightNumber.Trim();
        int left = 0;
        int right = sortedFlights.Count - 1;
        while (left <= right)
        {
            int mid = left + (right - left) / 2;
            int result =string.Compare(sortedFlights[mid].FlightNumber, targetFlightNumber, StringComparison.OrdinalIgnoreCase);
            if(result == 0) return sortedFlights[mid];
            else if(result<0) left = mid + 1;
            else right = mid - 1;
        }
        return null;
    }

    public List<Flight> FindFlightsUnderPrice(List<Flight> sortedByPriceFlights, decimal maxPrice)
    {
        if (sortedByPriceFlights == null || sortedByPriceFlights.Count == 0) return new List<Flight>();
        int left = 0;
        int right = sortedByPriceFlights.Count - 1;
        int boundaryIndex = sortedByPriceFlights.Count;

        while (left <= right)
        {
            int mid = left + (right - left) / 2;
            if (sortedByPriceFlights[mid].Price <= maxPrice) left = mid + 1;
            else
            {
                boundaryIndex = mid;
                right = mid - 1;
            }
        }
        return sortedByPriceFlights.GetRange(0, boundaryIndex);
    }

    public List<Flight> FilterFlights(List<Flight> flights, string? departureCode = null,
        string? arrivalCode = null, decimal? maxPrice = null, int? maxDurationMinutes = null, bool onlyAvailableSeats = false)
    {
        var results = new List<Flight>();
        if (flights == null) return results;
        foreach (var flight in flights)
        {
            if(!string.IsNullOrWhiteSpace(departureCode) &&!string.Equals(flight.DepartureCode, departureCode.Trim(), StringComparison.OrdinalIgnoreCase))
               continue;
            if(!string.IsNullOrWhiteSpace(arrivalCode) &&!string.Equals(flight.ArrivalCode, arrivalCode.Trim(), StringComparison.OrdinalIgnoreCase))
               continue;
            if(maxPrice.HasValue && flight.Price > maxPrice.Value)
                continue;
            if(maxDurationMinutes.HasValue && flight.DurationMinutes > maxDurationMinutes.Value)
                continue;
            if (onlyAvailableSeats && (flight.SeatMap == null || !Array.Exists(flight.SeatMap, occupied => !occupied)))
                continue;
            results.Add(flight);
        }
        return results;
    }
}