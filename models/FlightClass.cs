namespace AirportBookingApp.Domain;

[Flags]
public enum FlightClass
{
  Economy               = 0b0001,
  EconomyPlus           = 0b0010,
  Business              = 0b0100,
  Executive             = 0b1000,
  FirstClass            = 0b10000,

}