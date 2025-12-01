using Hotel.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Hotel.Application.Interfaces
{
    /// <summary>
    /// Repository spécifique pour gérer les paiements.
    /// </summary>
    public interface IPaymentRepository : IGenericRepository<Payment>
    {
        /// <summary>
        /// Récupère tous les paiements associés à une facture.
        /// </summary>
        Task<IEnumerable<Payment>> GetByInvoiceIdAsync(Guid invoiceId);

        /// <summary>
        /// Récupère les paiements effectués dans une plage de dates.
        /// </summary>
        Task<IEnumerable<Payment>> GetPaymentsByDateRangeAsync(DateTime start, DateTime end);
    }
}
