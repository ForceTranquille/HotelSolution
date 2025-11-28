using Hotel.Application.Interfaces;
using Hotel.Domain.Entities;

namespace Hotel.Application.Services;

public class RoomService : IRoomService
{
    private readonly IRoomRepository _roomRepo;

    public RoomService(IRoomRepository roomRepo)
    {
        _roomRepo = roomRepo;
    }

    public async Task<IEnumerable<Room>> GetAvailableRoomsAsync(DateTime start, DateTime end, string? type = null)
    {
        return await _roomRepo.GetAvailableRoomsAsync(start, end, type);
    }

    public async Task<Room?> GetRoomAsync(int id) => await _roomRepo.GetByIdAsync(id) as Room;
}
