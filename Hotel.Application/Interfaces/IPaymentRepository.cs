using Hotel.Domain.Entities;

namespace Hotel.Application.Interfaces;

public interface IPaymentRepository : IGenericRepository<Payment>
{
    // méthode utile pour reports
    Task<IEnumerable<Payment>> GetPaymentsByDateRangeAsync(DateTime start, DateTime end);
}
