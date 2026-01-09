using System.Text.Json.Serialization;
using AirportBookingApp.Domain;

namespace AirportBookingApp.ConsoleApp;
public static class BookingAppExtensions  {
  
#region Command
extension(Command cmd)
  {
    public static Command ParseFromString(string str)
    {
      if (string.IsNullOrWhiteSpace(str)) return Command.Unknown;

      var lowerStr = str.ToLower();
      return str switch
      {
        "s" => Command.SearchFlights,
        "b" => Command.BookFlight,
        "mb" => Command.ModifyUserBooking,
        "cb" => Command.CancelUserBooking,
        "vb" => Command.ViewUserBookings,
        "db" => Command.ViewAllBookings,
        "u" => Command.UploadFlights,
        "v" => Command.VerifyLastUploadedFlightData,
        "c" => Command.ViewFlightDataContstraints,
        "Exit" => Command.Exit,
        _ => Command.Unknown,
      };
    }

    public string StringCmd
    {
      get
      {
        return cmd switch
        {
          Command.SearchFlights => "s",
          Command.BookFlight => "b",
          Command.ModifyUserBooking => "mb",
          Command.CancelUserBooking => "cb",
          Command.ViewUserBookings => "vb",
          Command.ViewAllBookings => "db",
          Command.UploadFlights => "u",
          Command.VerifyLastUploadedFlightData => "v",
          Command.ViewFlightDataContstraints => "c",
          Command.Exit => "Exit",
          _ => "",
        };
      }
    }

    public string Description 
    {
      get {
        return cmd switch
        {
          Command.SearchFlights => "Search Flights",
          Command.BookFlight => "Book a Flight",
          Command.ModifyUserBooking => "Modify a booking",
          Command.CancelUserBooking => "Cancel a booking",
          Command.ViewUserBookings => "View your bookings",
          Command.ViewAllBookings => "View all passenger bookings",
          Command.UploadFlights => "Upload flights form csv file",
          Command.VerifyLastUploadedFlightData => "Validate flights from last upload",
          Command.ViewFlightDataContstraints => "View Flight Data constraints",
          Command.Exit => "Exit the program",
          _ => "",
        };
      }
    }
  }
#endregion

#region User Extensions

extension(User user)
  {
    [JsonIgnore]
    public HashSet<Command> AvailableCommands
    {
      get
      {
        return user.Role switch
        {
          UserType.Client => [
                        Command.SearchFlights,
              Command.BookFlight,
              Command.ViewUserBookings,
              Command.ModifyUserBooking,
              Command.CancelUserBooking,
              Command.Exit
                      ],
          UserType.Admin => [
                        Command.ViewAllBookings,
              Command.UploadFlights,
              Command.VerifyLastUploadedFlightData,
              Command.ViewFlightDataContstraints,
              Command.Exit
                      ],
          _ => [],
        };
      }
    }
  }

#endregion

}