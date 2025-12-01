using System.ComponentModel.DataAnnotations;

namespace Hotel.Domain.Entities;

public enum RoomStatus { Available, Reserved, Occupied, Maintenance }

public class Room
{
    public Guid Id { get; set; }

    [Required]
    [StringLength(10)]
    public string Number { get; set; } = null!;

    [Required]
    [StringLength(50)]
    public string Type { get; set; } = null!;

    [Range(0, double.MaxValue)]
    public decimal PricePerNight { get; set; }

    public string? Description { get; set; }

    public RoomStatus Status { get; set; } = RoomStatus.Available;

    // Navigation vers les réservations
    public List<Reservation> Reservations { get; set; } = new();
}
