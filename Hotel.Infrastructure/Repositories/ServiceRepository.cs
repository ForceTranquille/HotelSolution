using Hotel.Application.Interfaces;
using Hotel.Domain.Entities;
using Hotel.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Hotel.Infrastructure.Repositories
{
    public class ServiceRepository(HotelDbContext context) : IServiceRepository
    {
        private readonly HotelDbContext _context = context;

        // Lister tous les services
        public async Task<List<Service>> ListAsync()
            => await _context.Services.ToListAsync();

        // Implémentation explicite pour IGenericRepository
        async Task<IEnumerable<Service>> IGenericRepository<Service>.ListAsync()
            => await _context.Services.ToListAsync();

        // Obtenir un service par ID
        public async Task<Service?> GetByIdAsync(Guid id)
            => await _context.Services.FindAsync(id);

        // Obtenir un service par nom
        public async Task<Service?> GetByNameAsync(string name)
            => await _context.Services.FirstOrDefaultAsync(s => s.Name == name);

        // Ajouter un service
        public new async Task AddAsync(Service service)
            => await _context.Services.AddAsync(service);

        // Mettre à jour un service
        public void Update(Service service)
            => _context.Services.Update(service);

        // Supprimer un service
        public void Delete(Service service)
            => _context.Services.Remove(service);

        // Sauvegarder les changements
        public async Task SaveChangesAsync()
            => await _context.SaveChangesAsync();

        public async Task<Service?> GetByIdAsync(object id)
        {
            if (id == null) return null;

            // Convertir l'objet en Guid
            if (id is not Guid guidId)
            {
                // Tenter de parser si c'est une string
                if (id is string s && Guid.TryParse(s, out var parsed))
                    guidId = parsed;
                else
                    throw new ArgumentException("Id must be a Guid or a string representing a Guid", nameof(id));
            }

            return await _context.Services.FindAsync(guidId);
        }


        public async Task<List<Service>> GetServicesByPriceAsync(decimal minPrice)
        {
            return await _context.Services
                                 .Where(s => s.Price >= minPrice)
                                 .ToListAsync();
        }

    }
}
