using Hotel.Domain.Entities;
using System;
using System.Collections.Generic;

namespace Hotel.Domain.Entities
{
    public class Invoice
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        // Relation avec le client
        public Guid ClientId { get; set; }
        public Client Client { get; set; } = null!;

        // Relation optionnelle avec une réservation
        public Guid? ReservationId { get; set; }
        public Reservation? Reservation { get; set; }

        // Détails de la facture
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public decimal TotalAmount { get; set; }
        public bool IsPaid { get; set; } = false;

        // Lignes de la facture
        public List<InvoiceLine> Lines { get; set; } = new List<InvoiceLine>();
    }
}
