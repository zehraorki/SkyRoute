using System;
using System.Collections.Generic;

namespace SkyRoute.Models
{
    public class Reservation
    {
        public string PnrCode { get; set; }  = string.Empty;     
        public List<string> PassengerNationalIds { get; set; } = new();
        public List<string> FlightNumbers { get; set; }  = new();
        public DateTime ReservationDate { get; set; } 
        public List<string> SeatNumbers { get; set; }  = new(); 
        public bool IsPaid { get; set; }
        public decimal TotalAmount  { get; set; }
        
        public Reservation() { }

        public Reservation(List<string> passengerNationalIds,List<string>  flightNumbers,string pnrCode, DateTime reservationDate,List<string> seatNumbers,bool isPaid,decimal totalAmount)
        {
            PnrCode=pnrCode;
            PassengerNationalIds=passengerNationalIds;
            FlightNumbers=flightNumbers;
            ReservationDate=reservationDate;
            SeatNumbers=seatNumbers;
            IsPaid=isPaid;
            TotalAmount=totalAmount;
        }
    }
}