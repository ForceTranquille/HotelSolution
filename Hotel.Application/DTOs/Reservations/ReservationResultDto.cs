using Hotel.Domain.Entities;

namespace Hotel.Application.DTOs.Reservations
{
    public class ReservationResultDto
    {
        public Guid Id { get; set; }
        public string ReservationNumber { get; set; } = null!;
        public Guid ClientId { get; set; }
        public Guid? RoomId { get; set; }   // 🔥 FIX: avant Guid?
        public DateTime StartDate { get; set; }
        public int Nights { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; } = null!;
        public DateTime CreatedAt { get; set; }

        public ReservationResultDto() { }

        public ReservationResultDto(Reservation r)
        {
            Id = r.Id;
            ReservationNumber = r.ReservationNumber;
            ClientId = r.ClientId;
            RoomId = r.RoomId; // ok maintenant
            StartDate = r.StartDate;
            Nights = r.Nights;
            EndDate = r.EndDate;
            Status = r.Status.ToString();
            CreatedAt = r.CreatedAt;
        }
    }
}
