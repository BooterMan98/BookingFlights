using AirportBookingApp.Domain;

namespace AirportBookingApp.Queries;

public static class BookingQueriesExtensions
{
  #region Flight Filter Methods
  extension (IEnumerable<Flight> flights)
  {
    public IEnumerable<Flight> ByExactPrice(decimal price)
    {
      bool exactPricePredicate(Flight flight)
      {
        foreach (decimal tierPrice in flight.PricePerClass.Values)
        {
          if (tierPrice == price) return true;
        }
        return false;
      }

      return flights.Where(exactPricePredicate);
    }
    public IEnumerable<Flight> ByLowerPrice(decimal price)
    {
      bool lowerPricePredicate(Flight flight)
      {

        foreach (decimal tierPrice in flight.PricePerClass.Values)
        {
          if (tierPrice < price) return true;
        }
        return false;
      }
      return flights.Where(lowerPricePredicate);
    }
    public IEnumerable<Flight> ByHigerPrice(decimal price)
    {
      bool higherPricePredicate(Flight flight)
      {
        foreach (decimal tierPrice in flight.PricePerClass.Values)
        {
          if (tierPrice > price) return true;
        }
        return false;
      }
      return flights.Where(higherPricePredicate);
    }
    public IEnumerable<Flight> ByDepartureCountry(string country)
    {
      return flights.Where(flight => flight.DepartureCountry == country);
    }
    public IEnumerable<Flight> ByDestinationCountry(string country)
    {
      return flights.Where(flight => flight.DestinationCountry == country);
    }
    public IEnumerable<Flight> ByDepartureDate(DateTime date)
    {
      return flights.Where(flight => flight.DepartureDate.Date == date.Date);
    }
    public IEnumerable<Flight> ByDepartureAirport(string airport)
    {
      return flights.Where(flight => flight.DepartureAirport == airport);
    }
    public IEnumerable<Flight> ByArrivalAirport(string airport)
    {
      return flights.Where(flight => flight.ArrivalAirport == airport);
    }
    public IEnumerable<Flight> ByClass(FlightClass tier)
    {
      return flights.Where(flight => flight.AvailableClasses.HasFlag(tier));
    }

  }
#endregion

#region Booking Filter Merthods
// TODO
extension (IEnumerable<Booking> bookings)
  {
    public IEnumerable<Booking> byPassengerID(Guid passengerId)
    {
     return bookings.Where(book => book.PassengerId == passengerId); 
    }
    public IEnumerable<Booking> byFlightID(Guid flightID)
    {
      return bookings.Where(book => book.FlightId == flightID);
    }
    public IEnumerable<Booking> byFlightClass(FlightClass flightClass)
    {
      return bookings.Where(book => flightClass.HasFlag(book.BookedClass));
    }
    public IEnumerable<Booking> byStatus(BookingStatus status)
    {
      return bookings.Where(book => book.Status == status);
    }
  }
#endregion

}