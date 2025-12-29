using AirportBookingApp.Persistence;

namespace AirportBookingApp.Domain;

public class Booking : ISavableData
{
  public required Guid Id { get; init; }
  public required Guid PassengerId { get; init; }
  public required Guid FlightId { get; init; }
  public required FlightClass BookedClass { get; set; }
  public required BookingStatus Status { get; set; }
}