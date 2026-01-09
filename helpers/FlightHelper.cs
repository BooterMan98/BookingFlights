using AirportBookingApp.Domain;

namespace AirportBookingApp.Queries;

// Custom comparer for the Product class
class FlightHelper : IEqualityComparer<Flight>
{
    // Products are equal if their names and product numbers are equal.
    public bool Equals(Flight x, Flight y)
    {

        //Check whether the compared objects reference the same data.
        if (Object.ReferenceEquals(x, y)) return true;

        //Check whether any of the compared objects is null.
        if (Object.ReferenceEquals(x, null) || Object.ReferenceEquals(y, null))
            return false;
        
        bool DepartureCountry = x.DepartureCountry != y.DepartureCountry;
        if (DepartureCountry) return false;

        bool DepartureDate = x.DepartureDate != y.DepartureDate;
        if (DepartureDate) return false;

        bool DepartureAirport = x.DepartureAirport != y.DepartureAirport;
        if (DepartureAirport) return false;
        
        bool DestinationCountry = x.DestinationCountry != y.DestinationCountry;
        if (DestinationCountry) return false;
        
        bool ArrivalAirport = x.ArrivalAirport != y.ArrivalAirport;
        if (ArrivalAirport) return false;
        
        bool AvailableClasses = x.AvailableClasses != y.AvailableClasses;
        if (AvailableClasses) return false;
        
        bool AvailableSeats = x.AvailableSeats != y.AvailableSeats;
        if (AvailableSeats) return false;
        
        bool PricePerClass = x.PricePerClass != y.PricePerClass;
        if (PricePerClass) return false;
        
        //Check whether the products' properties are equal.
        return true;
    }

    // If Equals() returns true for a pair of objects
    // then GetHashCode() must return the same value for these objects.

    public int GetHashCode(Flight flight)
    {
        //Check whether the object is null
        if (Object.ReferenceEquals(flight, null)) return 0;

        //Get hash code for the Name field if it is not null.

        int hashDepartureCountry = flight.DepartureCountry.GetHashCode();
        int hashDepartureDate = flight.DepartureDate.GetHashCode();
        int hashDepartureAirport = flight.DepartureAirport.GetHashCode();
        int hashDestinationCountry = flight.DestinationCountry.GetHashCode();
        int hashArrivalAirport = flight.ArrivalAirport.GetHashCode();
        int hashAvailableClasses = flight.AvailableClasses.GetHashCode();
        int hashAvailableSeats = flight.AvailableSeats.GetHashCode();
        int hashPricePerClass = flight.PricePerClass.GetHashCode();
        //Calculate the hash code for the product.
        return hashDepartureCountry
            ^ hashDepartureDate
            ^ hashDepartureAirport
            ^ hashDestinationCountry
            ^ hashArrivalAirport
            ^ hashAvailableClasses
            ^ hashAvailableSeats
            ^ hashPricePerClass;
    }
}
