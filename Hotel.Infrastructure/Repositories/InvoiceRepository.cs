using Hotel.Application.Interfaces;
using Hotel.Domain.Entities;
using Hotel.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Infrastructure.Repositories
{
    public class InvoiceRepository(HotelDbContext context) : IInvoiceRepository
    {
        private readonly HotelDbContext _context = context;

        // Récupérer toutes les factures
        public async Task<List<Invoice>> ListAsync()
        {
            return await _context.Invoices.ToListAsync();
        }

        // Récupérer une facture par Id
        public async Task<Invoice?> GetByIdAsync(Guid id)
        {
            return await _context.Invoices.FindAsync(id);
        }

        // Ajouter une facture
        public async Task AddAsync(Invoice invoice)
        {
            await _context.Invoices.AddAsync(invoice);
        }

        // Mettre à jour une facture
        public void Update(Invoice invoice)
        {
            _context.Invoices.Update(invoice);
        }

        // Sauvegarder les changements
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
        // Supprimer une facture
        public void Delete(Invoice invoice)
        {
            _context.Invoices.Remove(invoice);
        }

    }
}
