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

    }
}


