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


  public override string ToString()
  {
          var template = """
      Flight from {0} to {1} at {2},
      Departing from airport {3}. Arriving at airport {4}
      Classes available: {5}
      Prices per Class: {6}
      ---
      """;

      var pricePerClassTemplate = "{0}: ${1}";
      string pricesStr;
      List<string> pricesList = [];
      foreach (var flightClass in Enum.GetValues<FlightClass>())
      {
        if (AvailableClasses.HasFlag(flightClass))
        {
          var classPriceStr = string.Format(pricePerClassTemplate, flightClass, PricePerClass[flightClass]);
          pricesList.Add(classPriceStr);
        }
      }
      pricesStr = string.Join(" | ", pricesList);

      return string.Format(template, DepartureCountry, DestinationCountry, DepartureDate,
      DepartureAirport, ArrivalAirport, AvailableClasses, pricesStr);

  }

}
