using Hotel.Domain.Entities;

namespace Hotel.Infrastructure.Data;

public static class HotelDbContextSeed
{
    public static async Task SeedAsync(HotelDbContext ctx)
    {
        // Rooms
        if (!ctx.Rooms.Any())
        {
            ctx.Rooms.AddRange(
                new Room { Number = "101", Type = "Single", PricePerNight = 120 },
                new Room { Number = "102", Type = "Double", PricePerNight = 160 },
                new Room { Number = "201", Type = "Suite", PricePerNight = 320 }
            );
        }

        // Test client
        if (!ctx.Clients.Any())
        {
            ctx.Clients.Add(new Client
            {
                FullName = "John Doe",
                Email = "john@example.com",
                Phone = "555-1234"
            });
        }

        await ctx.SaveChangesAsync();
    }
}
