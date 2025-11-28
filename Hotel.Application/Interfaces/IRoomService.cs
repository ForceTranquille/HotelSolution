using Hotel.Domain.Entities;

namespace Hotel.Application.Interfaces;

public interface IRoomService
{
    Task<IEnumerable<Room>> GetAvailableRoomsAsync(DateTime start, DateTime end, string? type = null);
    Task<Room?> GetRoomAsync(int id);
}
