using Hotel.Domain.Enums;

namespace Hotel.Domain.Entities
{
    public class Reservation
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string ReservationNumber { get; set; } = $"R-{Guid.NewGuid():N}"[..8];
        public Guid ClientId { get; set; }
        public Guid? RoomId { get; set; }
        public DateTime StartDate { get; set; }
        public int Nights { get; set; }
        public DateTime EndDate => StartDate.AddDays(Nights);
        public ReservationStatus Status { get; set; } = ReservationStatus.Booked;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Room? Room { get; set; } // ça existe déjà
        public Client? Client { get; set; }
        public decimal Price { get; set; }

        /// <summary>
        /// Indique si cette réservation occupe la chambre pendant la période demandée.
        /// Une réservation annulée ne bloque jamais la chambre.
        /// Le jour de départ est libre : un client peut arriver le jour où un autre part.
        /// </summary>
        public bool Overlaps(DateTime startDate, int nights)
        {
            if (Status == ReservationStatus.Cancelled) return false;
            var endDate = startDate.AddDays(nights);
            return StartDate < endDate && EndDate > startDate;
        }
    }
}


