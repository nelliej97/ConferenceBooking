
namespace ConferenceBooking.Domain
{
    public interface IBookingService
    {
        BookingResult CreateBooking(int roomId, DateTime start, DateTime end, string bookedBy);

        IReadOnlyList<Booking> GetBookingsForRoom(int roomId);

        bool IsRoomAvailable(int roomId, DateTime start, DateTime end);
    }
}
