using System;
using System.ComponentModel.DataAnnotations;

namespace Hotel.Application.DTOs.Rooms
{
    public class UpdateRoomDto
    {
        [Required] public string Number { get; set; } = null!;
        [Required] public string Type { get; set; } = null!;
        [Range(0, 10000)] public decimal PricePerNight { get; set; }
        public string? Description { get; set; }
    }
}
