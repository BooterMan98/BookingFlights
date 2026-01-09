using AirportBookingApp.Persistence;

namespace AirportBookingApp.Domain;

public class Booking : ISavableData
{
  public Guid Id { get; init; } = Guid.NewGuid();
  public required Guid PassengerId { get; init; }
  public required Guid FlightId { get; init; }
  public required FlightClass BookedClass { get; set; }
  public BookingStatus Status { get; set; } = BookingStatus.Valid;
}