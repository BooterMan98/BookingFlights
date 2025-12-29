using AirportBookingApp.Persistence;

namespace AirportBookingApp.Domain;

public class User : ISavableData
{
  public Guid Id { get; init; } = Guid.NewGuid();
  public UserType Role { get; init; } = UserType.Client;  
  public required string FirstName { get; set; }
  public required string LastName { get; set; }

}