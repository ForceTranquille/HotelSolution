namespace Hotel.Domain.Entities;

public enum ReservationStatus { Booked, Cancelled, NoShow, CheckedIn, Completed }

// Hotel.Domain.Entities.Reservation
public class Reservation
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string ReservationNumber { get; set; } = $"R-{Guid.NewGuid():N}".Substring(0, 12).ToUpper();

    public Guid ClientId { get; set; }
    public Client Client { get; set; } = null!;

    public int? RoomId { get; set; }
    public Room? Room { get; set; }

    public DateTime StartDate { get; set; }
    public int Nights { get; set; }

    // <-- setter ajouté pour que EF Core mappe la colonne
    public DateTime EndDate => StartDate.AddDays(Nights);



    public ReservationStatus Status { get; set; } = ReservationStatus.Booked;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

