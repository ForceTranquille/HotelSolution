using Hotel.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Hotel.Application.Interfaces
{
    /// <summary>
    /// Repository pour gérer les factures.
    /// </summary>
    public interface IInvoiceRepository
    {
        /// <summary>
        /// Liste toutes les factures.
        /// </summary>
        Task<List<Invoice>> ListAsync();

        /// <summary>
        /// Récupère une facture par son identifiant.
        /// </summary>
        Task<Invoice?> GetByIdAsync(Guid id);

        /// <summary>
        /// Ajoute une nouvelle facture.
        /// </summary>
        Task AddAsync(Invoice invoice);

        void Delete(Invoice invoice);
        /// <summary>
        /// Met à jour une facture existante.
        /// </summary>
        void Update(Invoice invoice);

        /// <summary>
        /// Persiste les changements dans la base de données.
        /// </summary>
        Task SaveChangesAsync();
    }
}
