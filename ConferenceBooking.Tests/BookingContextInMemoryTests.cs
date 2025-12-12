using ConferenceBooking.Data;
using ConferenceBooking.Domain;
using Microsoft.EntityFrameworkCore;

namespace ConferenceBooking.Tests
{
    public class BookingContextInMemoryTests
    {
        private BookingContext CreateInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<BookingContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new BookingContext(options);
        }

        [Fact]
        public void Should_Save_Booking_To_Database()
        {
            using var context = CreateInMemoryContext();

            var booking = new Booking
            {
                RoomId = 1,
                StartTime = new DateTime(2025, 1, 1, 10, 0, 0),
                EndTime = new DateTime(2025, 1, 1, 11, 0, 0),
                BookedBy = "Nellie"
            };

            context.Bookings.Add(booking);
            context.SaveChanges();

            var savedBooking = context.Bookings.Single();
            Assert.Equal(1, savedBooking.RoomId);
            Assert.Equal("Nellie", savedBooking.BookedBy);
            Assert.Equal(new DateTime(2025, 1, 1, 10, 0, 0), savedBooking.StartTime);
            Assert.Equal(new DateTime(2025, 1, 1, 11, 0, 0), savedBooking.EndTime);
        }

        [Fact]
        public void Should_Retrieve_Bookings_For_Specific_Room()
        {
            using var context = CreateInMemoryContext();

            context.Bookings.Add(new Booking
            {
                RoomId = 1,
                StartTime = new DateTime(2025, 1, 1, 9, 0, 0),
                EndTime = new DateTime(2025, 1, 1, 10, 0, 0),
                BookedBy = "Person1"
            });

            context.Bookings.Add(new Booking
            {
                RoomId = 1,
                StartTime = new DateTime(2025, 1, 1, 10, 0, 0),
                EndTime = new DateTime(2025, 1, 1, 11, 0, 0),
                BookedBy = "Person2"
            });

            context.Bookings.Add(new Booking
            {
                RoomId = 2,
                StartTime = new DateTime(2025, 1, 1, 9, 0, 0),
                EndTime = new DateTime(2025, 1, 1, 10, 0, 0),
                BookedBy = "OtherRoom"
            });

            context.SaveChanges();

            var bookingsForRoom1 = context.Bookings
                .Where(b => b.RoomId == 1)
                .OrderBy(b => b.StartTime)
                .ToList();

            Assert.Equal(2, bookingsForRoom1.Count);
            Assert.All(bookingsForRoom1, b => Assert.Equal(1, b.RoomId));
            Assert.Equal("Person1", bookingsForRoom1[0].BookedBy);
            Assert.Equal("Person2", bookingsForRoom1[1].BookedBy);
        }
    }
}
