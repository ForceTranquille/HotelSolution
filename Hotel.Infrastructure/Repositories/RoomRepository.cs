using Hotel.Application.Interfaces;
using Hotel.Domain.Entities;
using Hotel.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Infrastructure.Repositories;

public class RoomRepository : GenericRepository<Room>, IRoomRepository
{
    public RoomRepository(HotelDbContext ctx) : base(ctx) { }

    public async Task<IEnumerable<Room>> GetAvailableRoomsAsync(DateTime start, DateTime end, string? type = null)
    {
        var reservedRoomIds = await _ctx.Reservations
            .Where(r => r.StartDate < end && r.EndDate > start && r.Status != ReservationStatus.Cancelled)
            .Select(r => r.RoomId)
            .ToListAsync();

        var query = _ctx.Rooms.Where(r => !reservedRoomIds.Contains(r.Id));

        if (!string.IsNullOrEmpty(type))
            query = query.Where(r => r.Type == type);

        return await query.ToListAsync();
    }
}
