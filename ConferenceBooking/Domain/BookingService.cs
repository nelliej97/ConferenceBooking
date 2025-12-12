using System.Collections.ObjectModel;

namespace ConferenceBooking.Domain
{
    public class BookingService : IBookingService
    {
        private readonly List<Booking> _bookings = new();

        public BookingResult CreateBooking(int roomId, DateTime start, DateTime end, string bookedBy)
        {
            if (start >= end)
            {
                return new BookingResult(BookingStatus.InvalidTime, null);
            }

            foreach (var b in _bookings.Where(b => b.RoomId == roomId))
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
                Id = _bookings.Count + 1,
                RoomId = roomId,
                StartTime = start,
                EndTime = end,
                BookedBy = bookedBy
            };

            _bookings.Add(booking);

            return new BookingResult(BookingStatus.Success, booking);
        }

        public IReadOnlyList<Booking> GetBookingsForRoom(int roomId)
        {
            var result = _bookings
                .Where(b => b.RoomId == roomId)
                .ToList();

            return new ReadOnlyCollection<Booking>(result);
        }

        public bool IsRoomAvailable(int roomId, DateTime start, DateTime end)
        {
            if (start >= end)
            {
                return false;
            }

            foreach (var b in _bookings.Where(b => b.RoomId == roomId))
            {
                bool overlaps =
                    start < b.EndTime &&
                    end > b.StartTime;

                if (overlaps)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
