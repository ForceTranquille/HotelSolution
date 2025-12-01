using Hotel.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Hotel.Application.Interfaces
{
    // IServiceRepository hérite de IGenericRepository<Service>
    public interface IServiceRepository : IGenericRepository<Service>
    {
        // Retourne tous les services
        new Task<List<Service>> ListAsync();

        // Obtenir un service par son ID
        Task<Service?> GetByIdAsync(Guid id);

        // Obtenir un service par son nom
        Task<Service?> GetByNameAsync(string name);

        // Ajouter un service
        new Task AddAsync(Service service);

        // Mettre à jour un service
        new void Update(Service service);

        // Supprimer un service
        new void Delete(Service service);

        // Sauvegarder les changements
        new Task SaveChangesAsync();
        Task<List<Service>> GetServicesByPriceAsync(decimal minPrice);
    }
}
