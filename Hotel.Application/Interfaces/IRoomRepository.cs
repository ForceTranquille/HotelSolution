using Hotel.Domain.Entities;

namespace Hotel.Application.Interfaces;

public interface IRoomRepository : IGenericRepository<Room>
{
    Task<IEnumerable<Room>> GetAvailableRoomsAsync(DateTime start, DateTime end, string? type = null);

    // Ajouter cette méthode pour récupérer une chambre par numéro
    Task<Room?> GetByNumberAsync(string number);
}
