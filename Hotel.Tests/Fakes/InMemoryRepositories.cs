using Hotel.Application.Interfaces;
using Hotel.Domain.Entities;

namespace Hotel.Tests.Fakes;

/// <summary>
/// Dépôts en mémoire : on teste la logique métier sans base de données.
/// </summary>
public class InMemoryRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly List<T> Items = new();
    private readonly Func<T, object> _getId;

    public InMemoryRepository(Func<T, object> getId) => _getId = getId;

    public Task<T?> GetByIdAsync(object id) =>
        Task.FromResult(Items.FirstOrDefault(i => _getId(i).Equals(id)));

    public Task<IEnumerable<T>> ListAsync() => Task.FromResult<IEnumerable<T>>(Items.ToList());

    public Task AddAsync(T entity) { Items.Add(entity); return Task.CompletedTask; }

    public void Update(T entity) { }

    public void Delete(T entity) => Items.Remove(entity);

    public Task SaveChangesAsync() => Task.CompletedTask;
}

public class InMemoryClientRepository : InMemoryRepository<Client>, IClientRepository
{
    public InMemoryClientRepository() : base(c => c.Id) { }

    public Task<Client?> GetByEmailAsync(string email) =>
        Task.FromResult(Items.FirstOrDefault(c => c.Email == email));
}

public class InMemoryRoomRepository : InMemoryRepository<Room>, IRoomRepository
{
    public InMemoryRoomRepository() : base(r => r.Id) { }

    public Task<IEnumerable<Room>> GetAvailableRoomsAsync(DateTime start, DateTime end, string? type = null) =>
        throw new NotSupportedException();

    public Task<Room?> GetByNumberAsync(string number) =>
        Task.FromResult(Items.FirstOrDefault(r => r.Number == number));
}

public class InMemoryReservationRepository : InMemoryRepository<Reservation>, IReservationRepository
{
    public InMemoryReservationRepository() : base(r => r.Id) { }

    // Même filtre que le vrai dépôt EF Core (ReservationRepository)
    public Task<IEnumerable<Reservation>> GetByDateRangeAsync(DateTime start, DateTime end) =>
        Task.FromResult<IEnumerable<Reservation>>(
            Items.Where(r => r.StartDate < end && r.StartDate.AddDays(r.Nights) > start).ToList());

    public Task<Reservation?> GetByReservationNumberAsync(string number) =>
        Task.FromResult(Items.FirstOrDefault(r => r.ReservationNumber == number));

    public IQueryable<Reservation> Query() => Items.AsQueryable();

    public Task<bool> HasOverlapAsync(Guid roomId, DateTime startDate, int nights, Guid? excludeReservationId = null) =>
        Task.FromResult(Items.Any(r => r.RoomId == roomId && r.Id != excludeReservationId && r.Overlaps(startDate, nights)));

    public Task<List<Reservation>> ListAsync(int page, int pageSize) =>
        Task.FromResult(Items.Skip((page - 1) * pageSize).Take(pageSize).ToList());
}
