using Hotel.Application.Interfaces;
using Hotel.Domain.Entities;
using Hotel.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Infrastructure.Repositories;

public class RoomRepository : GenericRepository<Room>, IRoomRepository
{
    private readonly HotelDbContext _ctx;

    public RoomRepository(HotelDbContext ctx) : base(ctx)
    {
        _ctx = ctx;
    }

    // Récupérer les chambres disponibles sur une plage de dates, optionnellement filtrées par type
    public async Task<IEnumerable<Room>> GetAvailableRoomsAsync(DateTime start, DateTime end, string? type = null)
    {
        // Étape 1 : récupérer les IDs des chambres déjà réservées
        var reservedRoomIds = await _ctx.Reservations
            .Where(r => r.StartDate < end && r.StartDate.AddDays(r.Nights) > start
                        && r.Status != ReservationStatus.Cancelled)
            .Select(r => r.RoomId)
            .Where(id => id.HasValue)  // filtrer les null
            .Select(id => id!.Value)
            .ToListAsync();

        // Étape 2 : filtrer les chambres disponibles
        var query = _ctx.Rooms.AsQueryable();

        if (reservedRoomIds.Any())
        {
            query = query.Where(r => !reservedRoomIds.Contains(r.Id));
        }

        if (!string.IsNullOrEmpty(type))
        {
            query = query.Where(r => r.Type == type);
        }

        return await query.ToListAsync();
    }
}
