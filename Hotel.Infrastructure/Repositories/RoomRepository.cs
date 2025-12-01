using Hotel.Application.Interfaces;
using Hotel.Domain.Entities;
using Hotel.Domain.Enums;
using Hotel.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Infrastructure.Repositories;

public class RoomRepository(HotelDbContext ctx) : GenericRepository<Room>(ctx), IRoomRepository
{

    // ------------------- 1. Récupérer une chambre par numéro -------------------
    public async Task<Room?> GetByNumberAsync(string number)
    {
        return await _ctx.Rooms.FirstOrDefaultAsync(r => r.Number == number);
    }

    // ------------------- 2. Récupérer les chambres disponibles -------------------
    public async Task<IEnumerable<Room>> GetAvailableRoomsAsync(DateTime start, DateTime end, string? type = null)
    {
        var query = _ctx.Rooms.AsQueryable();

        // Filtrer les chambres réservées
        query = query.Where(r => !_ctx.Reservations
            .Where(res => res.StartDate < end && res.EndDate > start
                          && res.Status != ReservationStatus.Cancelled
                          && res.RoomId.HasValue)
            .Select(res => res.RoomId!.Value)
            .Contains(r.Id)
        );

        // Filtrer par type si nécessaire
        if (!string.IsNullOrEmpty(type))
            query = query.Where(r => r.Type == type);

        return await query.ToListAsync();
    }
}
