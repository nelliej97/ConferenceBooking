using ConferenceBooking.Data;
using ConferenceBooking.Domain;

namespace ConferenceBooking.Services
{
    public class EfBookingService : IBookingService
    {
        private readonly BookingContext _context;

        public EfBookingService(BookingContext context)
        {
            _context = context;
        }

        public BookingResult CreateBooking(int roomId, DateTime start, DateTime end, string bookedBy)
        {
            if (start >= end)
            {
                return new BookingResult(BookingStatus.InvalidTime, null);
            }

            var existingBookings = _context.Bookings
                .Where(b => b.RoomId == roomId)
                .ToList();

            foreach (var b in existingBookings)
            {
                bool overlaps =
                    start < b.EndTime &&
                    end > b.StartTime;

                if (overlaps)
                {
                    return new BookingResult(BookingStatus.Overlapping, null);
                }
            }

            var booking = new Booking
            {
                RoomId = roomId,
                StartTime = start,
                EndTime = end,
                BookedBy = bookedBy
            };

            _context.Bookings.Add(booking);
            _context.SaveChanges();

            return new BookingResult(BookingStatus.Success, booking);
        }

        public IReadOnlyList<Booking> GetBookingsForRoom(int roomId)
        {
            return _context.Bookings
                .Where(b => b.RoomId == roomId)
                .OrderBy(b => b.StartTime)
                .ToList();
        }

        public bool IsRoomAvailable(int roomId, DateTime start, DateTime end)
        {
            if (start >= end)
                return false;

            return !_context.Bookings
                .Where(b => b.RoomId == roomId)
                .Any(b =>
                    start < b.EndTime &&
                    end > b.StartTime
                );
        }
    }
}
