using CsvHelper.Configuration.Attributes;
using AirportBookingApp.Persistence;

namespace AirportBookingApp.Domain;

public class Flight : ISavableData
{

  public Guid Id { get; set; } = Guid.NewGuid();

  // Departure
  public required string DepartureCountry { get; init; }
  public required DateTime DepartureDate { get; init; }
  public required string DepartureAirport { get; init; }

  // Arrival
  public required string DestinationCountry { get; init; }
  public required string ArrivalAirport { get; init; }

  // Flights classes and seats
  public required FlightClass AvailableClasses { get; init; }
  
  [TypeConverter(typeof(FlightClassDictionaryConverter<int>))]
  public required Dictionary<FlightClass, int> AvailableSeats { get; set; } = [ ];
  [TypeConverter(typeof(FlightClassDictionaryConverter<decimal>))]
  public required Dictionary<FlightClass, decimal> PricePerClass { get; set; } = [ ];

}
