using Hotel.Domain.Entities;

namespace Hotel.Application.DTOs.Reservations
{
    public class ReservationResponseDto
    {
        public Guid Id { get; set; }
        public string ReservationNumber { get; set; } = null!;

        // Info client
        public ClientDto Client { get; set; } = null!;

        // Info chambre
        public RoomDto? Room { get; set; }

        public DateTime StartDate { get; set; }
        public int Nights { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; } = null!;
        public DateTime CreatedAt { get; set; }

        public ReservationResponseDto(Reservation r)
        {
            Id = r.Id;
            ReservationNumber = r.ReservationNumber;

            Client = new ClientDto
            {
                Id = r.Client.Id,
                FullName = r.Client.FullName
            };

            if (r.Room != null)
            {
                Room = new RoomDto
                {
                    Id = r.Room.Id,
                    Number = r.Room.Number,
                    Type = r.Room.Type
                };
            }

            StartDate = r.StartDate;
            Nights = r.Nights;
            EndDate = r.EndDate;
            Status = r.Status.ToString();
            CreatedAt = r.CreatedAt;
        }
    }

    public class ClientDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = null!;
    }

    public class RoomDto
    {
        public Guid Id { get; set; }
        public string Number { get; set; } = null!;
        public string Type { get; set; } = null!;
    }
}
