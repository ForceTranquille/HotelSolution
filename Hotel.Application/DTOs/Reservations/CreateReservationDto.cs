using System;
using System.ComponentModel.DataAnnotations;

namespace Hotel.Application.DTOs.Reservations
{
    public class CreateReservationDto
    {
        public Guid ClientId { get; set; }
        public Guid? PreferredRoomId { get; set; } // <- changer ici
        public DateTime StartDate { get; set; }
        public int Nights { get; set; }
    }

}
