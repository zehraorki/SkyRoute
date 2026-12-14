using System;

namespace SkyRoute.Models
{
    public class Flight
    {
        public string FlightNumber { get; set; } = string.Empty;    
        public string DepartureCode { get; set; } = string.Empty;    
        public string ArrivalCode { get; set; }  = string.Empty;    
        public decimal Price { get; set; }           
        public int DurationMinutes { get; set; }     
        public DateTime DepartureTime { get; set; }
        public int TotalSeats { get; set; }
        public bool[] SeatMap { get; set; }

        public Flight()
        {
            
        }
        public Flight(string flightNumber,string departureCode,string arrivalCode, decimal price,int durationMinutes, DateTime departureTime,int totalSeats,bool[] seatMap)
        {
            FlightNumber=flightNumber;
            DepartureCode=departureCode;
            ArrivalCode=arrivalCode;
            Price=price;
            DepartureTime=departureTime;
            DurationMinutes=durationMinutes;
            TotalSeats=totalSeats;
            SeatMap=seatMap;
        }
    }
}