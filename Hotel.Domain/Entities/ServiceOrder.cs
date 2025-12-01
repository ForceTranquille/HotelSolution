using System;

namespace Hotel.Domain.Entities
{
    public class ServiceOrder
    {
        public Guid Id { get; set; } = Guid.NewGuid();   // Identifiant unique de la commande
        public Guid ReservationId { get; set; }          // La réservation liée
        public Guid ServiceId { get; set; }              // Le service commandé
        public int Quantity { get; set; }                // Quantité commandée
        public DateTime OrderedAt { get; set; }          // Date/heure de la commande
        public decimal TotalPrice { get; set; }

        // Relations (optionnelles pour EF Core)
        public Reservation? Reservation { get; set; }
        public Service? Service { get; set; }
    }
}
