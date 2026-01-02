using AirportBookingApp.Domain;

namespace AirportBookingApp.Queries;

public record BookingDetails
{
  public required Flight BookedFlight;
  public required Booking BookingInfo;
  public required User Passenger;
}