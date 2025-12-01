using Hotel.Application.Interfaces;
using Hotel.Domain.Entities;

namespace Hotel.Application.Services
{
    public class InvoiceService(IInvoiceRepository repo) : IInvoiceService
    {
        private readonly IInvoiceRepository _repo = repo;

        public async Task<List<Invoice>> GetAllAsync()
        {
            return await _repo.ListAsync();
        }

        public async Task<Invoice?> GetByIdAsync(Guid id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<Invoice> CreateAsync(Invoice invoice)
        {
            await _repo.AddAsync(invoice);
            await _repo.SaveChangesAsync();
            return invoice;
        }

        public async Task<Invoice?> UpdateAsync(Guid id, Invoice invoice)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return null;

            existing.TotalAmount = invoice.TotalAmount;
            existing.ClientId = invoice.ClientId;
            existing.IsPaid = invoice.IsPaid;

            _repo.Update(existing);
            await _repo.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var invoice = await _repo.GetByIdAsync(id);
            if (invoice == null) return false;

            _repo.Delete(invoice);
            await _repo.SaveChangesAsync();
            return true;
        }
    }
}
