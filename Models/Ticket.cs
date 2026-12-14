using System;
using System.Collections.Generic;
namespace SkyRoute.Models;
public class Ticket
{
    public string TicketNumber { get; set; } = string.Empty;
    public string PnrCode { get; set; } = string.Empty;
    public Passenger Passenger { get; set; } = new Passenger();
    public List<string> SeatNumbers { get; set; } = new();
    public List<Flight> Flights { get; set; } = new();
    public decimal TotalPrice { get; set; } 
    public DateTime IssuedDate { get; set; } 
    
    public Ticket() {}

    public Ticket(string ticketNumber, string pnrCode, List<string> seatNumbers, List<Flight> flights, DateTime issuedDate,Passenger passenger,decimal totalPrice)
    {
        TicketNumber = ticketNumber;
        PnrCode = pnrCode;
        SeatNumbers = seatNumbers;
        Flights = flights;
        IssuedDate = issuedDate;
        Passenger = passenger;
        TotalPrice = totalPrice;
    }
    
}