using CsvHelper.Configuration.Attributes;
using AirportBookingApp.Persistence;
using System.ComponentModel.DataAnnotations;

namespace AirportBookingApp.Domain;

public class Flight : ISavableData
{

  public Guid Id { get; set; } = Guid.NewGuid();

  // Departure
  [StringLength(20, MinimumLength = 2)]
  [Required]
  public required string DepartureCountry { get; init; }

  [DataType(DataType.DateTime)]
  [Range(typeof(DateTime), "01/12/25", "01/12/3999")] // TODO: Replace with custom validation attribute.
  [Required]
  public required DateTime DepartureDate { get; init; }

  [StringLength(20, MinimumLength = 3)]
  [Required]

  public required string DepartureAirport { get; init; }

  [StringLength(20, MinimumLength = 2)]
  [Required]
  // Arrival
  public required string DestinationCountry { get; init; }

  [StringLength(20, MinimumLength = 3)]
  [Required]

  public required string ArrivalAirport { get; init; }

  // Flights classes and seats
  [EnumDataType(typeof(FlightClass))]
  [Required]
  public required FlightClass AvailableClasses { get; init; }

  //Todo: Add attributes to validate these 
  [TypeConverter(typeof(FlightClassDictionaryConverter<int>))]
  [Required]
  public required Dictionary<FlightClass, int> AvailableSeats { get; set; } = [ ];
  
  [TypeConverter(typeof(FlightClassDictionaryConverter<decimal>))]
  [Required]
  public required Dictionary<FlightClass, decimal> PricePerClass { get; set; } = [ ];


  public override string ToString()
  {
          var template = """
      Flight from {0} to {1} at {2},
      Departing from airport {3}. Arriving at airport {4}
      Classes available: {5}
      Prices per Class: {6}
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
