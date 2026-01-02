using AirportBookingApp.Persistence;
using AirportBookingApp.Domain;
using System.Numerics;
using System.Globalization;
using System.Text;
using AirportBookingApp.Queries;

namespace AirportBookingApp.ConsoleApp;

class Controller
{
  private User? CurrentUser { get; set; }

  private IEnumerable<Flight> lastSearchResults = [];

  private IEnumerable<Flight> lastFlightUpload = [];

  public void FirstAction()
  {
    while (CurrentUser == null)
    {    
      string firstName = AskforStringInput("Please enter your first name:");
      var users = Reposository.GetUsers();
      string lastName = AskforStringInput("Please enter your last name:");
      User? user = null;
      try {
      user = users
        .SingleOrDefault(user => user.FirstName == firstName && user.LastName == lastName);
        // .Select(user => user);
        CurrentUser = user;
      } catch (InvalidOperationException)
      {
        Console.WriteLine("More than one result was found. Please review the user storage for name duplicates.");
        Environment.Exit(1);
      }
      if (user is null)
      {
        
        string answer = AskforStringInput($"""
        User not found. Do you want to create a new user with the folowing information?
        First Name : {firstName}
        Last Name: {lastName}
        Answer 'y' to create the new user.
        """);

        if ( answer == "y")
        {
          User newUser = new()
          {
            FirstName = firstName,
            LastName = lastName
          };
          CurrentUser = newUser;
          users.Add(newUser);
          Reposository.SaveData(users);
        }
      }
    }

  }
  
  public bool AskForCmdAndExec()
  {
    var posibleCmd = AskforStringInput(GetCmdPrompt());
    Command cmd = Command.ParseFromString(posibleCmd);
    switch (cmd) {
      case Command.SearchFlights: {
        SearchFlights();
        break;
      }
      case Command.BookFlight: {
        BookFlight();
        break;
      }
      case Command.ModifyUserBooking: {
        ModifyBooking();
        break;
      }
      case Command.CancelUserBooking: {
        CancelBooking();
        break;
      }
      case Command.ViewUserBookings: {
        ViewUserBookings();
        break;
      }
      case Command.ViewAllBookings: {
        break;
      }
      case Command.UploadFlights: {
        UploadFlights();
        break;
      }
      case Command.VerifyLastUploadedFlightData: {
        VerifyLastUploadedFlightData();
        break;
      }
      case Command.ViewFlightDataContstraints: {
        ViewFlightDataContstraints();
        break;
      }
      case Command.Exit: {
        return false;
      }
      case Command.Unknown: {
        break;
      }
    }
    return true;
  }

  private string GetCmdPrompt()
  {
    if (CurrentUser is null) return "";
    var cmdPromptBuilder = new StringBuilder();
    cmdPromptBuilder.AppendLine("Please enter one of the following commands");
    var template = "{0} : {1}";
    foreach (var cmd in CurrentUser.AvailableCommands)
    {
      var cmdDescriptor = String.Format(template, cmd.StringCmd, cmd.Description);
      cmdPromptBuilder.AppendLine(cmdDescriptor);
    }
    return cmdPromptBuilder.ToString();
  }


  public void Salute()
  {
    if (CurrentUser is null) return;
  
    Console.WriteLine($"Hello {CurrentUser.FirstName} {CurrentUser.LastName}!");
  }

  private static string AskforStringInput(string prompt)
  {
    while (true) {
      Console.WriteLine(prompt);
      var input = Console.ReadLine();

      if (!String.IsNullOrWhiteSpace(input))
        return input;
      
      Console.WriteLine("Input not valid. Try again.");
    }
  }

  private static TNumber AskforNumberInput<TNumber>(string prompt) where TNumber : INumber<TNumber>
  {
    while (true) {
      Console.WriteLine(prompt);
      string? input = Console.ReadLine();
      var allowedNumbers = NumberStyles.Any;
      if (TNumber.TryParse(input, allowedNumbers, null, out TNumber? number))
        return number; 

      Console.WriteLine("Input not valid. Try again.");
    }
  }

  private static TEnum AskForEnumInput<TEnum>(string prompt) where TEnum: struct, Enum
  {
    while (true) {
      Console.WriteLine(prompt);
      string? input = Console.ReadLine();
      if (Enum.TryParse(input, out TEnum result))
        return result;

      Console.WriteLine("Input not valid. Try again.");
    }
  }

/// <summary>
/// Creates a multiline strings that details posible int values for an Enum Type
/// </summary>
/// <typeparam name="TEnum">The Enum type to get values from </typeparam>
/// <returns>A multine string</returns>
  private static string GetEnumOptionsForPrompt<TEnum>() where TEnum: struct, Enum
  {
    var enumValues = Enum.GetValues<TEnum>();
    StringBuilder optionsBuilder = new();
    foreach (var value in enumValues)
    {
      optionsBuilder.AppendLine($"{(int)(object)value}: {value.ToString()}");
    }
    return optionsBuilder.ToString();
  }

#region Commads executions
  private void SearchFlights()
  {
    Console.WriteLine("Searching for Flights...");
    var flights = Reposository.GetFlights();
    IEnumerable<Flight> filteredFlights = flights;
    string responce = AskforStringInput("Do you want to search filter your search? y/any");
    if ( responce == "y")
    {
      var parameterSearchDescriptions = """
      Please enter the number of the desired parameters:
      1: Price
      2: Departure Country
      3: Destination Country
      4: Departure Date
      5: Departure Airport
      6: Arrival Airport
      7: Flight Class
      """;
      string shouldContinue;

      do 
      {
        var parameter = AskForEnumInput<FlightSearchParameter>(parameterSearchDescriptions);
        switch (parameter) {
          case FlightSearchParameter.Price:
            { 
              var input = AskforNumberInput<Decimal>("Enter a number");
              filteredFlights = filteredFlights.ByExactPrice(input);
              break;
            }        
          case FlightSearchParameter.DepartureCountry:
            {
              var input = AskforStringInput("Enter the country name");
              filteredFlights = filteredFlights.ByDepartureCountry(input);
              break;
            }
          case FlightSearchParameter.DestinationCountry:
            {
              var input = AskforStringInput("Enter the country name");
              filteredFlights = filteredFlights.ByDestinationCountry(input);
              break;
            }
          case FlightSearchParameter.DepartureAirport:
            {
              var input = AskforStringInput("Enter airport abbreviation");
              filteredFlights = filteredFlights.ByDepartureAirport(input);
              break;
            }
          case FlightSearchParameter.ArrivalAirport:
            {
              var input = AskforStringInput("Enter airport abbreviation");
              filteredFlights = filteredFlights.ByArrivalAirport(input);
              break;
            }
          case FlightSearchParameter.FlightClass:
            {
              var input = AskForEnumInput<FlightClass>("Enter the class Name");
              filteredFlights = filteredFlights.ByClass(input);
              break;
            }
          case FlightSearchParameter.DepartureDate:
            {
              var input = AskforStringInput("Enter the date: (YYYY-MM-DD)");
              if (DateTime.TryParse(input, out var dateParameter))
                filteredFlights = filteredFlights.ByDepartureDate(dateParameter);
              break;
            }
        }
        shouldContinue = AskforStringInput("Do you want to add more parameters in your search? y/any");
      } while (shouldContinue == "y");
    }
    lastSearchResults = filteredFlights;
    foreach (var flight in filteredFlights)
    {
      Console.WriteLine("#######");

      Console.WriteLine(flight);
      Console.WriteLine("#######");
    }
  }

  private void BookFlight()
  {
    if (CurrentUser is null) return;
    if (!lastSearchResults.Any())
    {
      Console.WriteLine("No previous search results available. Please search for flights first.");
      return;
    }

    var template = """
    {0,-5}:

    {1}
    ---------
    """;
    var listDelimeter = "=========";
  
    Console.WriteLine(listDelimeter);
    foreach ( (int index, Flight flight) in lastSearchResults.Index()) {
      Console.WriteLine(template, index, flight);
    }
    Console.WriteLine(listDelimeter);
    int chosenFlightIndex;
    do {
    chosenFlightIndex = AskforNumberInput<int>("Please select one flight from the list above. To select, enter the number of the flight");
    } while (chosenFlightIndex < 0 || chosenFlightIndex > lastSearchResults.Count());

  
    var chosenFlight = lastSearchResults.ElementAt(chosenFlightIndex);
    StringBuilder pricesPerClass = new();
    foreach (var flightClass in Enum.GetValues<FlightClass>())
    {
      if (chosenFlight.AvailableClasses.HasFlag(flightClass)) {
              var classPriceStr = $"{(int)flightClass} - {flightClass}: ${chosenFlight.PricePerClass[flightClass]}";
              pricesPerClass.AppendLine(classPriceStr);

      }
    }
    var flightClassPrompt = $"""
    Please choose your preffered flight class from the following options
    {pricesPerClass}
    """;
    FlightClass chosenClass;
    bool isNotSingleFlag;
    bool isClassNotAvailable;
    do
    {
      chosenClass = AskForEnumInput<FlightClass>(flightClassPrompt);
      isNotSingleFlag = ((int)chosenClass & ((int)chosenClass -1)) != 0;
      isClassNotAvailable = !chosenFlight.AvailableClasses.HasFlag(chosenClass);
    } while (isClassNotAvailable || isNotSingleFlag);
  
    Booking newBooking = new()
    {
      PassengerId = CurrentUser.Id,
      FlightId = chosenFlight.Id,
      BookedClass = chosenClass
    };
  
    Reposository.addBooking(newBooking);
    Console.WriteLine("Flight booked!");
  }


  private void ViewUserBookings()
  {
    var userBookings = Reposository.GetBookings().byPassengerID(CurrentUser!.Id);
    
    if (!userBookings.Any())
    {
      Console.WriteLine("You have not made any bookings yet.");
      return;
    }

    StringBuilder result = new();
    var template = """
      Flight from {0} to {1} at {2},
      Departing from airport {3}. Arriving at airport {4}
      Booked class: {5}
      Status: {6}
    """;

    result.AppendLine("=========");
    foreach( var booking in userBookings)
    {
        var flight = RetrieveFlightFromBooking(booking);
        result.AppendLine(string.Format(template, flight.DepartureCountry, flight.DestinationCountry, flight.DepartureDate, flight.DepartureAirport, flight.ArrivalAirport, booking.BookedClass, booking.Status));
        result.AppendLine("=========");
    }
    Console.WriteLine(result);
  }


  public void ModifyBooking()
  // TODO: refactor to reduce many code duplications
  {
    var AllBookings = Reposository.GetBookings();
    var userBookings = AllBookings.byPassengerID(CurrentUser!.Id);
    if (!userBookings.Any())
    {
      Console.WriteLine("You have not made any bookings yet.");
      return;
    }

    StringBuilder result = new();
    var template = """
      {7})    Flight from {0} to {1} at {2},
              Departing from airport {3}. Arriving at airport {4}
              Booked class: {5}
              Status: {6}
    """;
    result.AppendLine("=========");
    foreach ((int index, var booking) in userBookings.Index())
    {
      var flight = RetrieveFlightFromBooking(booking);
              result.AppendLine(string.Format(template, flight.DepartureCountry, flight.DestinationCountry, flight.DepartureDate, flight.DepartureAirport, flight.ArrivalAirport, booking.BookedClass, booking.Status, index));
        result.AppendLine("=========");
    }
    Console.WriteLine(result);
    int chosenBookingIndex;
    do {
    chosenBookingIndex = AskforNumberInput<int>("Please select one booking from the list above. To select, enter the number of the booking");
    } while (chosenBookingIndex < 0 || chosenBookingIndex >= userBookings.Count());

    var bookingToEdit = userBookings.ElementAt(chosenBookingIndex);
    var bookedFlight = RetrieveFlightFromBooking(bookingToEdit);

    FlightClass newFlightClass;
    StringBuilder pricesPerClass = new();
    pricesPerClass.AppendLine("Please select one of the following classes to modify booking");
    foreach (var flightClass in Enum.GetValues<FlightClass>())
    {
      if (bookedFlight.AvailableClasses.HasFlag(flightClass)) {
              var classPriceStr = $"{(int)flightClass} - {flightClass}: ${bookedFlight.PricePerClass[flightClass]}";
              pricesPerClass.AppendLine(classPriceStr);
      }
    }
        bool isNotSingleFlag;
    bool isClassNotAvailable;

    do
    {
      newFlightClass = AskForEnumInput<FlightClass>(pricesPerClass.ToString());
      isNotSingleFlag = ((int)newFlightClass & (int)newFlightClass - 1) != 0;
      isClassNotAvailable = !bookedFlight.AvailableClasses.HasFlag(newFlightClass);
    } while ( isClassNotAvailable | isNotSingleFlag);

    bookingToEdit.BookedClass = newFlightClass;
    Reposository.SaveData(AllBookings);

  }

    public void CancelBooking()
  // TODO: refactor to reduce many code duplications
  {
    var AllBookings = Reposository.GetBookings();
    var userBookings = AllBookings.byPassengerID(CurrentUser!.Id).byStatus(BookingStatus.Valid);
    if (!userBookings.Any())
    {
      Console.WriteLine("You have not made any bookings or any valid ones.");
      return;
    }

    StringBuilder result = new();
    var template = """
      {7})    Flight from {0} to {1} at {2},
              Departing from airport {3}. Arriving at airport {4}
              Booked class: {5}
              Status: {6}
    """;
    result.AppendLine("=========");
    foreach ((int index, var booking) in userBookings.Index())
    {
      var flight = RetrieveFlightFromBooking(booking);
              result.AppendLine(string.Format(template, flight.DepartureCountry, flight.DestinationCountry, flight.DepartureDate, flight.DepartureAirport, flight.ArrivalAirport, booking.BookedClass, booking.Status, index));
        result.AppendLine("=========");
    }
    Console.WriteLine(result);
    int chosenBookingIndex;
    do {
    chosenBookingIndex = AskforNumberInput<int>("Please select one booking from the list above. To select, enter the number of the booking");
    } while (chosenBookingIndex < 0 || chosenBookingIndex >= userBookings.Count());

    var bookingToCancel = userBookings.ElementAt(chosenBookingIndex);
    bookingToCancel.Status = BookingStatus.Cancelled;
    Reposository.SaveData(AllBookings);

    Console.WriteLine("Booking cancelled.");

  }

  public void UploadFlights()
  {
    string? path;
    path = AskforStringInput("Please enter absolute path for csv file");
    var newFlights = Reposository.ReadCsvFlight(path);

    lastFlightUpload = newFlights;

    var validatedFlights = newFlights.Where( flight => ModelValidator.TryValidateModel(flight, out _));

    var flights = Reposository.GetFlights();

    var updatedFlights = flights.Union(validatedFlights, new FlightHelper());

    var flightsAddedCount = validatedFlights.Except(flights, new FlightHelper()).Count();

    Console.WriteLine($"{flightsAddedCount} flights added!");

    Reposository.SaveData(updatedFlights.ToList());


  }


public void VerifyLastUploadedFlightData()
  {
    foreach (var flightToValidate in lastFlightUpload)
    {
    if (!ModelValidator.TryValidateModel(flightToValidate, out var results))
      {
        results.ForEach( r => Console.WriteLine(r.ErrorMessage));
      }
    }
  }

public void ViewFlightDataContstraints()
  {
    Console.WriteLine("Flight Data Constraints:");
    
    ModelConstraintsVisualizer.GetPropertyConstraints(typeof(Flight));
  }
#endregion

private static Flight RetrieveFlightFromBooking(Booking booking)
  {
    var flights = Reposository.GetFlights();
    try 
    {
      var flight = flights.Single(flight => flight.Id == booking.FlightId);
      return flight;
    } catch (InvalidOperationException e)
    {
      Console.WriteLine($"Something occurred while trying to ge flight with ID: {booking.FlightId}. Error Message: {e.Message}");
      throw;
    }
  }
}