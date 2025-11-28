using Hotel.Domain.Entities;

namespace Hotel.Application.Interfaces;

public interface IReservationRepository : IGenericRepository<Reservation>
{
    Task<IEnumerable<Reservation>> GetByDateRangeAsync(DateTime start, DateTime end);
    Task<Reservation?> GetByReservationNumberAsync(string number);
}
