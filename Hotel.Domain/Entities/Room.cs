namespace Hotel.Domain.Entities;

public enum RoomStatus { Available, Reserved, Occupied, Maintenance }

public class Room
{
    public int Id { get; set; }
    public string Number { get; set; } = null!;
    public string Type { get; set; } = null!;
    public decimal PricePerNight { get; set; }
    public string? Description { get; set; }

    public RoomStatus Status { get; set; } = RoomStatus.Available;

    public List<Reservation> Reservations { get; set; } = new();
}
