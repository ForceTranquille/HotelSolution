using Hotel.Application.Interfaces;
using Hotel.Domain.Entities;
using Hotel.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Infrastructure.Repositories;

public class PaymentRepository : GenericRepository<Payment>, IPaymentRepository
{
    public PaymentRepository(HotelDbContext ctx) : base(ctx)
    {
    }

    public async Task<IEnumerable<Payment>> GetByInvoiceIdAsync(Guid invoiceId)
    {
        return await _ctx.Payments
            .Where(p => p.InvoiceId == invoiceId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Payment>> GetPaymentsByDateRangeAsync(DateTime start, DateTime end)
    {
        return await _ctx.Payments
            .Where(p => p.PaidAt >= start && p.PaidAt < end)
            .ToListAsync();
    }
}
