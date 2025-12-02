using Hotel.Application.Interfaces;
using Hotel.Domain.Entities;
using Hotel.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Infrastructure.Repositories
{
    public class ReservationRepository(HotelDbContext ctx)
        : GenericRepository<Reservation>(ctx), IReservationRepository
    {
        // ---------------------- GET BY DATE RANGE ----------------------
        public async Task<IEnumerable<Reservation>> GetByDateRangeAsync(DateTime start, DateTime end)
        {
            return await _ctx.Reservations
                .Include(r => r.Client)
                .Include(r => r.Room)
                .Where(r => r.StartDate < end && r.StartDate.AddDays(r.Nights) > start)
                .ToListAsync();
        }

        // ---------------------- GET BY RESERVATION NUMBER ----------------------
        public async Task<Reservation?> GetByReservationNumberAsync(string number)
        {
            return await _ctx.Reservations
                .Include(r => r.Client)
                .Include(r => r.Room)
                .FirstOrDefaultAsync(r => r.ReservationNumber == number);
        }

        // ---------------------- CHECK ROOM OVERLAP ----------------------
        public async Task<bool> HasOverlapAsync(Guid roomId, DateTime startDate, int nights, Guid? excludeReservationId = null)
        {
            var endDate = startDate.AddDays(nights);

            IQueryable<Reservation> query = _ctx.Reservations
                .Where(r => r.RoomId == roomId);

            // Exclude current reservation (for updates)
            if (excludeReservationId.HasValue)
            {
                query = query.Where(r => r.Id != excludeReservationId.Value);
            }

            // Check for overlap
            return await query.AnyAsync(r =>
                r.StartDate < endDate &&
                r.StartDate.AddDays(r.Nights) > startDate
            );
        }

        // ---------------------- GET ALL RESERVATIONS WITH PAGINATION ----------------------
        public async Task<List<Reservation>> ListAsync(int page, int pageSize)
        {
            return await _ctx.Reservations
                .Include(r => r.Client)
                .Include(r => r.Room)
                .OrderByDescending(r => r.StartDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        // ---------------------- OPTIONAL: GET BY ID ----------------------
        public async Task<Reservation?> GetByIdAsync(Guid id)
        {
            return await _ctx.Reservations
                .Include(r => r.Client)
                .Include(r => r.Room)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public IQueryable<Reservation> Query()
        {
            return _ctx.Reservations.AsQueryable();
        }

    }
}
