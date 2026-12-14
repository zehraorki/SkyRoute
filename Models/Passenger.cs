using System;

namespace SkyRoute.Models
{
    public class Passenger
    {
        public string NationalId { get; set; } = string.Empty;
        
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PnrCode { get; set; } = string.Empty;    
        
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        
        public string PassengerType { get; set; } = string.Empty;
        
        public Passenger() { }

        public Passenger(string nationalId,string firstName,string lastName, string pnrCode,string email, string phoneNumber,string passengerType)
        {
            NationalId=nationalId;
            FirstName=firstName;
            LastName=lastName;
            PnrCode=pnrCode;
            Email=email;
            PhoneNumber=phoneNumber;
            PassengerType=passengerType;
        }
    }
}