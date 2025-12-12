using ConferenceBooking.Data;
using ConferenceBooking.Domain;
using ConferenceBooking.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

services.AddDbContext<BookingContext>(options =>
{
    options.UseSqlite("Data Source=booking_demo.db");
});

services.AddScoped<IBookingService, EfBookingService>();

var provider = services.BuildServiceProvider();

using (var scope = provider.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BookingContext>();

    db.Database.EnsureDeleted();
    db.Database.EnsureCreated();

    if (!db.Rooms.Any())
    {
        db.Rooms.Add(new Room { Name = "Conference Room 1" });
        db.SaveChanges();
    }
}

using (var scope = provider.CreateScope())
{
    var bookingService = scope.ServiceProvider.GetRequiredService<IBookingService>();

    var result = bookingService.CreateBooking(
        1,
        DateTime.Now.AddHours(1),
        DateTime.Now.AddHours(2),
        "DemoUser"
    );

    Console.WriteLine($"Booking status: {result.Status}");
}

Console.WriteLine("DI setup complete!");
