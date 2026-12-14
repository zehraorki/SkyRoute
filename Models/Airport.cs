using System;

namespace SkyRoute.Models
{
    public class Airport
    {
        public string Code { get; set; } = string.Empty;
        public string City {get;set;} = string.Empty;
        public string Name {get;set;} = string.Empty;
        
        public string Country {get;set;} = string.Empty;
        public double Latitude {get;set;} = 0;
        public double Longitude {get;set;} = 0;
        public double X {get;set;}
        public double Y {get;set;}

        public Airport(){ }

        public Airport(string code, string city, string name, string country, double x = 0, double y = 0, double latitude = 0, double longitude = 0)
        {
            Code = code.Trim().ToUpperInvariant();
            City = city;
            Name = name;
            Country = country;
            Latitude = latitude != 0 ? latitude : x;
            Longitude = longitude != 0 ? longitude : y;
            X = x != 0 ? x : latitude;
            Y = y != 0 ? y : longitude;
        }
    }
}