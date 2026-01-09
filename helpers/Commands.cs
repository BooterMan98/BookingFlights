namespace AirportBookingApp.ConsoleApp;

public enum Command
{
  // Client
  SearchFlights,
  BookFlight,
  ViewUserBookings,
  ModifyUserBooking,
  CancelUserBooking,
// Admin
  ViewAllBookings,
  UploadFlights,
  VerifyLastUploadedFlightData,
  ViewFlightDataContstraints,

// Misc

  Exit,
  Unknown,
}