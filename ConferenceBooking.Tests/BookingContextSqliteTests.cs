using ConferenceBooking.Data;
using ConferenceBooking.Domain;
using Microsoft.EntityFrameworkCore;

namespace ConferenceBooking.Tests
{
    public class BookingContextSqliteTests
    {
        private const string DatabaseFileName = "booking_test.db";

        private BookingContext CreateSqliteContext()
        {
            var dbName = $"booking_test_{Guid.NewGuid()}.db";

            var options = new DbContextOptionsBuilder<BookingContext>()
                .UseSqlite($"Data Source={dbName}")
                .Options;

            var context = new BookingContext(options);

            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();

            return context;
        }

        [Fact]
        public void Should_Save_Booking_To_Real_Sqlite_Database()
        {
            using var context = CreateSqliteContext();

            var room = new Room
            {
                Name = "Room 1"
            };
            context.Rooms.Add(room);
            context.SaveChanges();

            var booking = new Booking
            {
                RoomId = room.Id,
                StartTime = new DateTime(2025, 1, 1, 10, 0, 0),
                EndTime = new DateTime(2025, 1, 1, 11, 0, 0),
                BookedBy = "Nellie"
            };

            context.Bookings.Add(booking);
            context.SaveChanges();

            var savedBooking = context.Bookings.Single();
            Assert.Equal(room.Id, savedBooking.RoomId);
            Assert.Equal("Nellie", savedBooking.BookedBy);
        }


        [Fact]
        public void Should_Retrieve_Bookings_From_Real_Sqlite_Database()
        {
            using var context = CreateSqliteContext();

            var room = new Room { Name = "Room 1" };
            context.Rooms.Add(room);
            context.SaveChanges();

            context.Bookings.Add(new Booking
            {
                RoomId = room.Id,
                StartTime = new DateTime(2025, 1, 1, 9, 0, 0),
                EndTime = new DateTime(2025, 1, 1, 10, 0, 0),
                BookedBy = "Person1"
            });

            context.Bookings.Add(new Booking
            {
                RoomId = room.Id,
                StartTime = new DateTime(2025, 1, 1, 10, 0, 0),
                EndTime = new DateTime(2025, 1, 1, 11, 0, 0),
                BookedBy = "Person2"
            });

            context.SaveChanges();

            var bookingsForRoom1 = context.Bookings
                .Where(b => b.RoomId == room.Id)
                .OrderBy(b => b.StartTime)
                .ToList();

            Assert.Equal(2, bookingsForRoom1.Count);
            Assert.All(bookingsForRoom1, b => Assert.Equal(room.Id, b.RoomId));
        }
    }
}
