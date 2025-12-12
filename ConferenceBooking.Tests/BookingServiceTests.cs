using ConferenceBooking.Domain;

namespace ConferenceBooking.Tests
{
    public class BookingServiceTests
    {
        [Fact]
        public void CreateBooking_Should_Return_Success_When_No_Existing_Bookings()
        {
            var service = CreateServiceWithEmptyData();
            var start = new DateTime(2025, 1, 1, 10, 0, 0);
            var end = new DateTime(2025, 1, 1, 11, 0, 0);

            var result = service.CreateBooking(1, start, end, "Nellie");

            Assert.Equal(BookingStatus.Success, result.Status);
            Assert.NotNull(result.Booking);
            Assert.Equal(1, result.Booking!.RoomId);
            Assert.Equal(start, result.Booking!.StartTime);
            Assert.Equal(end, result.Booking!.EndTime);

        }

        [Fact]
        public void CreateBooking_Should_Return_Overlapping_When_Booking_Conflicts()
        {
            var service = CreateServiceWithEmptyData();

            var existingStart = new DateTime(2025, 1, 1, 10, 0, 0);
            var existingEnd = new DateTime(2025, 1, 1, 11, 0, 0);

            service.CreateBooking(1, existingStart, existingEnd, "Nellie");

            var newStart = new DateTime(2025, 1, 1, 10, 30, 0);
            var newEnd = new DateTime(2025, 1, 1, 11, 30, 0);

            var result = service.CreateBooking(1, newStart, newEnd, "TestUser");

            Assert.Equal(BookingStatus.Overlapping, result.Status);
            Assert.Null(result.Booking);
        }

        [Fact]
        public void IsRoomAvailable_Should_Return_True_When_No_Bookings()
        {
            var service = CreateServiceWithEmptyData();
            var start = new DateTime(2025, 1, 1, 10, 0, 0);
            var end = new DateTime(2025, 1, 1, 11, 0, 0);

            var available = service.IsRoomAvailable(1, start, end);

            Assert.True(available);
        }

        [Fact]
        public void IsRoomAvailable_Should_Return_False_When_Booking_Overlaps()
        {

            var service = CreateServiceWithEmptyData();

            var existingStart = new DateTime(2025, 1, 1, 10, 0, 0);
            var existingEnd = new DateTime(2025, 1, 1, 11, 0, 0);
            service.CreateBooking(1, existingStart, existingEnd, "Nellie");

            var newStart = new DateTime(2025, 1, 1, 10, 30, 0);
            var newEnd = new DateTime(2025, 1, 1, 11, 30, 0);

            var available = service.IsRoomAvailable(1, newStart, newEnd);

            Assert.False(available);
        }

        [Fact]
        public void GetBookingsForRoom_Should_Return_Empty_List_When_No_Bookings()
        {
            var service = CreateServiceWithEmptyData();

            var bookings = service.GetBookingsForRoom(1);

            Assert.NotNull(bookings);
            Assert.Empty(bookings);
        }

        [Fact]
        public void GetBookingsForRoom_Should_Return_Only_Bookings_For_Specified_Room()
        {
            var service = CreateServiceWithEmptyData();

            var start1 = new DateTime(2025, 1, 1, 9, 0, 0);
            var end1 = new DateTime(2025, 1, 1, 10, 0, 0);
            var start2 = new DateTime(2025, 1, 1, 10, 0, 0);
            var end2 = new DateTime(2025, 1, 1, 11, 0, 0);
            var startOther = new DateTime(2025, 1, 1, 12, 0, 0);
            var endOther = new DateTime(2025, 1, 1, 13, 0, 0);

            service.CreateBooking(1, start1, end1, "Nellie");
            service.CreateBooking(1, start2, end2, "Nellie");

            service.CreateBooking(2, startOther, endOther, "Nellie");

            var bookingsForRoom1 = service.GetBookingsForRoom(1);

            Assert.Equal(2, bookingsForRoom1.Count);
            Assert.All(bookingsForRoom1, b => Assert.Equal(1, b.RoomId));
        }



        private IBookingService CreateServiceWithEmptyData()
        {
            return new BookingService();
        }
    }
}
