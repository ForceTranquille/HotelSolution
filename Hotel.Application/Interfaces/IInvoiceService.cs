using Hotel.Application.DTOs;
using Hotel.Domain.Entities;

namespace Hotel.Application.Interfaces
{
    public interface IInvoiceService
    {
        Task<List<Invoice>> GetAllAsync();
        Task<Invoice?> GetByIdAsync(Guid id);
        Task<Invoice> CreateAsync(Invoice invoice);
        Task<Invoice?> UpdateAsync(Guid id, Invoice invoice);
        Task<bool> DeleteAsync(Guid id);
    }
}
