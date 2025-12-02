using System;

namespace Hotel.Application.DTOs.Reservations
{
    public class ReservationListDto
    {
        public Guid Id { get; set; }
        public string Client { get; set; } = string.Empty;
        public string Room { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }
}
