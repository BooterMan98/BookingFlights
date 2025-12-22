
using System.ComponentModel;
using System.Globalization;
using CsvHelper;
using CsvHelper.TypeConversion;

class Reposository
{
  public static List<Flight> GetAllFlights() => [
    new Flight {
      DepartureCountry = "USA",
      DepartureDate = DateTime.Parse("2025-12-25T10:00:00"),
      DepartureAirport = "JFK",
      DestinationCountry = "UK",
      ArrivalAirport = "LHR",
      AvailableClasses = FlightClass.Economy | FlightClass.Business,
      AvailableSeats = new Dictionary<FlightClass, int> {
        { FlightClass.Economy, 150 },
        { FlightClass.Business, 50 }
      },
      PricePerClass = new Dictionary<FlightClass, decimal> {
        { FlightClass.Economy, 500.00m },
        { FlightClass.Business, 1500.00m }
      }
    },
      new Flight {
      DepartureCountry = "CL",
      DepartureDate = DateTime.Parse("2025-12-26T10:00:00"),
      DepartureAirport = "AMB",
      DestinationCountry = "USA",
      ArrivalAirport = "JFK",
      AvailableClasses = FlightClass.Economy | FlightClass.Business | FlightClass.FirstClass,
      AvailableSeats = new Dictionary<FlightClass, int> {
        { FlightClass.Economy, 150 },
        { FlightClass.Business, 50 },
        { FlightClass.FirstClass, 10}
      },
      PricePerClass = new Dictionary<FlightClass, decimal> {
        { FlightClass.Economy, 500.00m },
        { FlightClass.Business, 1500.00m },
        { FlightClass.FirstClass, 5000.00m }
      }
    },
      new Flight {
      DepartureCountry = "USA",
      DepartureDate = DateTime.Parse("2024-12-27T10:00:00"),
      DepartureAirport = "JFK",
      DestinationCountry = "UK",
      ArrivalAirport = "LHR",
      AvailableClasses = FlightClass.Economy | FlightClass.Business,
      AvailableSeats = new Dictionary<FlightClass, int> {
        { FlightClass.Economy, 150 },
        { FlightClass.Business, 50 }
      },
      PricePerClass = new Dictionary<FlightClass, decimal> {
        { FlightClass.Economy, 500.00m },
        { FlightClass.Business, 1500.00m }
      }
    },
    ];

    public static void Save(List<Flight> items)
  {
    using var writer = new StreamWriter("./flights.csv");
    using var csv = new CsvWriter(writer, CultureInfo.CurrentCulture);
    csv.WriteRecords(items);
  }    

  public static List<Flight> Read()
  {
    using (var reader = new StreamReader("./flights.csv"))
    using (var csv = new CsvReader(reader, CultureInfo.CurrentCulture))
    {
      return csv.GetRecords<Flight>().ToList();
    }
  }


}