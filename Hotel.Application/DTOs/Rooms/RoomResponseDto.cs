using Hotel.Domain.Entities;
using System;

namespace Hotel.Application.DTOs.Rooms
{
    public class RoomResponseDto
    {
        public Guid Id { get; set; }
        public string Number { get; set; } = null!;
        public string Type { get; set; } = null!;
        public decimal PricePerNight { get; set; }
        public string? Description { get; set; }
    }
}
