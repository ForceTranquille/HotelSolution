using System;
using System.ComponentModel.DataAnnotations;
using Hotel.Domain.Entities;
using Hotel.Domain.Enums;

namespace Hotel.Application.DTOs.Reservations
{
    public class UpdateReservationDto
    {
        [Required] public DateTime StartDate { get; set; }
        [Range(1, 365)] public int Nights { get; set; }
        public Guid? RoomId { get; set; }
        public ReservationStatus Status { get; set; }
    }
}
