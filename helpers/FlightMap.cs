using System.Globalization;
using AirportBookingApp.Domain;
using CsvHelper.Configuration;

namespace AirportBookingApp.Persistence;

class FlightMap: ClassMap<Flight>
{
  public FlightMap()
  {
    AutoMap(CultureInfo.CurrentCulture);
    Map(m => m.Id).Optional();
  }
}