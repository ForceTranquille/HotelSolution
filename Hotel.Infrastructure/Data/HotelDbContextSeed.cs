using Hotel.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Infrastructure.Data;

public static class HotelDbContextSeed
{
    public static async Task SeedAsync(HotelDbContext ctx)
    {
        // Create DB/schema from model if no migrations are used (dev only)
        await ctx.Database.EnsureCreatedAsync();

        // Rooms
        if (!await ctx.Rooms.AnyAsync())
        {
            ctx.Rooms.AddRange(
                new Room { Id = Guid.NewGuid(), Number = "101", Type = "Single", PricePerNight = 120 },
                new Room { Id = Guid.NewGuid(), Number = "102", Type = "Double", PricePerNight = 160 },
                new Room { Id = Guid.NewGuid(), Number = "201", Type = "Suite", PricePerNight = 320 }
            );
        }

        // Test client
        if (!ctx.Clients.Any())
        {
            ctx.Clients.Add(new Client
            {
                Id = Guid.NewGuid(),
                FullName = "John Doe",
                Email = "john@example.com",
                Phone = "555-1234"
            });
        }


        await ctx.SaveChangesAsync();
    }
}