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
        ViewBookings();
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
      string shouldContinue;
      do 
      {
        filteredFlights = FilterFlight(filteredFlights);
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

private void ViewBookings()
  {
    IEnumerable<Booking> unfilteredBookings = Reposository.GetBookings();
    IEnumerable<Flight> unfilteredFlights = Reposository.GetFlights();
    IEnumerable<User> unfilteredUsers = Reposository.GetUsers();

    IEnumerable<Flight> filteredFlights;
    IEnumerable<Booking> filteredBookings;
    IEnumerable<User> filteredUsers;


    var filterBookingAnswer = AskforStringInput("Do you want to filter bookings? y/any");
    
    if (filterBookingAnswer == "y")
    {
      string shouldContinue;
      do {
        (filteredFlights, filteredBookings, filteredUsers) = FilterBookingDetails(unfilteredFlights, unfilteredBookings, unfilteredUsers);
        shouldContinue = AskforStringInput("Continue filtering? y/any");
        unfilteredFlights = filteredFlights;
        unfilteredBookings = filteredBookings;
        unfilteredUsers = filteredUsers;
      } while (shouldContinue == "y");
    } else
    {
      filteredBookings = unfilteredBookings;
      filteredFlights = unfilteredFlights;
      filteredUsers = unfilteredUsers;
    }

    IEnumerable<BookingDetails> bookingDetails = 
      from booking in filteredBookings
      join flight in filteredFlights on booking.FlightId equals flight.Id
      join user in filteredUsers on booking.PassengerId equals user.Id
      select new BookingDetails()
      {
        BookedFlight = flight,
        Passenger = user,
        BookingInfo = booking
      };
    StringBuilder result = new();
    var template = """
              Passenger: {8} {9}.
      {7})    Flight from {0} to {1} at {2},
              Departing from airport {3}. Arriving at airport {4}
              Booked class: {5}
              Status: {6}
    """;
    result.AppendLine("=========");
    foreach ((int index, var bookingDetail) in bookingDetails.Index())
    {
        result.AppendLine(string.Format(template, bookingDetail.BookedFlight.DepartureCountry, bookingDetail.BookedFlight.DestinationCountry, bookingDetail.BookedFlight.DepartureDate, bookingDetail.BookedFlight.DepartureAirport, bookingDetail.BookedFlight.ArrivalAirport, bookingDetail.BookingInfo.BookedClass, bookingDetail.BookingInfo.Status, index, bookingDetail.Passenger.FirstName, bookingDetail.Passenger.LastName));
        result.AppendLine("=========");
    }
    Console.WriteLine(result);
  }
#endregion


private static IEnumerable<Flight> FilterFlight(IEnumerable<Flight> flights)
  {
    var parameterSearchDescriptions = new StringBuilder();

    parameterSearchDescriptions.AppendLine("Please choose one of the following search parameters:");
    parameterSearchDescriptions.Append(GetEnumOptionsForPrompt<FlightSearchParameter>());

    var parameter = AskForEnumInput<FlightSearchParameter>(parameterSearchDescriptions.ToString());
    switch (parameter) {
      case FlightSearchParameter.Price:
        { 
          var input = AskforNumberInput<Decimal>("Enter a number");
          return flights.ByExactPrice(input);
        }        
      case FlightSearchParameter.DepartureCountry:
        {
          var input = AskforStringInput("Enter the country name");
          return flights.ByDepartureCountry(input);
        }
      case FlightSearchParameter.DestinationCountry:
        {
          var input = AskforStringInput("Enter the country name");
          return flights.ByDestinationCountry(input);
        }
      case FlightSearchParameter.DepartureAirport:
        {
          var input = AskforStringInput("Enter airport abbreviation");
          return flights.ByDepartureAirport(input);
        }
      case FlightSearchParameter.ArrivalAirport:
        {
          var input = AskforStringInput("Enter airport abbreviation");
          return flights.ByArrivalAirport(input);
        }
      case FlightSearchParameter.FlightClass:
        {
          var flightClassPropmt = $"""
          Please choose one of the following flight classes:
          {GetEnumOptionsForPrompt<FlightClass>()}
          """;
          var input = AskForEnumInput<FlightClass>("Enter the class Name");
          return flights.ByClass(input);
        }
      case FlightSearchParameter.DepartureDate:
        {
          var input = AskforStringInput("Enter the date: (YYYY-MM-DD)");
          if (DateTime.TryParse(input, out var dateParameter))
            return flights.ByDepartureDate(dateParameter);
          break;
        }
    }
    return flights;
  }

  private static (IEnumerable<Flight>, IEnumerable<Booking>, IEnumerable<User>) FilterBookingDetails(IEnumerable<Flight> unfilteredFlights, IEnumerable<Booking> unfilteredBookings, IEnumerable<User> unfilteredUsers)
  {
    var parameterSearchDescriptions =  new StringBuilder();
    parameterSearchDescriptions.AppendLine("Please choose one of the following search parameters:");
    parameterSearchDescriptions.Append(GetEnumOptionsForPrompt<BookingSearchParameter>());
    var parameter = AskForEnumInput<BookingSearchParameter>(parameterSearchDescriptions.ToString());
    switch (parameter)
    {
      case BookingSearchParameter.FlightParameters: 
      {
        var filteredFlight = FilterFlight(unfilteredFlights);
        return (filteredFlight, unfilteredBookings, unfilteredUsers);
      }
      case BookingSearchParameter.BookedClass:
        {
          var BookedclassPrompt = $"""
          Please enter one of the folowing options:
          {GetEnumOptionsForPrompt<FlightClass>()}
          """;
          var requestedClass = AskForEnumInput<FlightClass>(BookedclassPrompt);
          var filteredBookings = unfilteredBookings.byFlightClass(requestedClass);
          return (unfilteredFlights, filteredBookings, unfilteredUsers);
        }
        case BookingSearchParameter.PassengerName:
        {
          var firstName = AskforStringInput("Please enter first name");
          var lastName =AskforStringInput("Please enter last name");
          var filteredUsers = 
            from user in unfilteredUsers
            where (user.FirstName == firstName) && (user.LastName == lastName)
            select user;
          return (unfilteredFlights, unfilteredBookings, filteredUsers);
        }
    }

    return (unfilteredFlights, unfilteredBookings, unfilteredUsers);
  }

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