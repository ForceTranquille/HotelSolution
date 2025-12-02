using System;
using System.ComponentModel.DataAnnotations;

namespace Hotel.Application.DTOs.Reservations
{
    public class CreateUpdateReservationDto
    {
        [Required]
        public Guid ClientId { get; set; }

        public Guid? PreferredRoomId { get; set; } // <- doit être nullable

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        [Range(1, 365)]
        public int Nights { get; set; }

        [Required]
        public string Status { get; set; } = "Booked";

        [Required]
        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }
    }
}
