
using System.ComponentModel;
using System.Globalization;
using System.Text.Json;
using CsvHelper;
using AirportBookingApp.Domain;

namespace AirportBookingApp.Persistence;

public class Reposository
{
  private static readonly string SaveLocation = "./data/";
  private static readonly string UserLocation = $"{SaveLocation}users.json";

  private static readonly string FlightsLocation = $"{SaveLocation}flights.json";
  private static readonly string BookingsLocation = $"{SaveLocation}bookings.json";

  public static bool SaveData<TType> (List<TType> data) where TType : ISavableData
  {
    string jsonString = JsonSerializer.Serialize(data);
    string fileLocation;
    switch (data)
    {
      case List<User> users:
        fileLocation = UserLocation;
        break;
      case List<Flight> flights:
        fileLocation = FlightsLocation;
        break;
      case List<Booking> bookings:
        fileLocation = BookingsLocation;
        break;
      default:
        return false;
    }
    Directory.CreateDirectory(SaveLocation);
    File.WriteAllText(fileLocation, jsonString);
    return true;
  }

  public static List<Flight> GetFlights()
  {
    string jsonString = File.ReadAllText(FlightsLocation);
    return JsonSerializer.Deserialize<List<Flight>>(jsonString)!;
  }

public static List<Booking> GetBookings()
  {
    string jsonString;
    try {
      if (!File.Exists(BookingsLocation))
        jsonString = "[]";
      else
        jsonString = File.ReadAllText(BookingsLocation);
    } catch (FileNotFoundException e)
    {
      Console.WriteLine($"Something occurred while trying to read data: {e.Message}");
      return [];
    }
    try
    {
      return JsonSerializer.Deserialize<List<Booking>>(jsonString)!;
    } catch(JsonException e)
    {
      Console.WriteLine($"Something ocurring while parsing booking.json contents: {e.Message}");
      Console.WriteLine("Returning empty array");
      return [];
    }
  }
  public static List<User> GetUsers()
  {
    string jsonString = File.ReadAllText(UserLocation);
    return JsonSerializer.Deserialize<List<User>>(jsonString)!;
  }

  public static void addBooking(Booking newBooking)
  {
    var bookings = GetBookings();
    bookings.Add(newBooking);
    SaveData(bookings);
  }
[Obsolete]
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

  public static List<Flight> ReadCsvFlight(string path)
  {
    if (!File.Exists(path))
      return [];
    using (var reader = new StreamReader(path))
    using (var csv = new CsvReader(reader, CultureInfo.CurrentCulture))
    {
      csv.Context.RegisterClassMap<FlightMap>();
      return csv.GetRecords<Flight>().ToList();
    }
  }


}