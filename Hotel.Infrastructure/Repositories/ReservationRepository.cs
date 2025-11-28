using Hotel.Application.Interfaces;
using Hotel.Domain.Entities;
using Hotel.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Infrastructure.Repositories;


public class ReservationRepository : GenericRepository<Reservation>, IReservationRepository
{
    public ReservationRepository(HotelDbContext ctx) : base(ctx) { }

    public async Task<IEnumerable<Reservation>> GetByDateRangeAsync(DateTime start, DateTime end)
    {
        return await _ctx.Reservations
            .Include(r => r.Client)
            .Include(r => r.Room)
            .Where(r => r.StartDate < end && r.StartDate.AddDays(r.Nights) > start)
            .ToListAsync();
    }

    public async Task<Reservation?> GetByReservationNumberAsync(string number)
    {
        return await _ctx.Reservations
            .Include(r => r.Client)
            .Include(r => r.Room)
            .FirstOrDefaultAsync(r => r.ReservationNumber == number);
    }
}
