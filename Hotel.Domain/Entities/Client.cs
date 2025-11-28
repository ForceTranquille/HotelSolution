namespace Hotel.Domain.Entities;

public class Client
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FullName { get; set; } = null!;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? CreditCardMask { get; set; } // keep last 4 digits only

    public List<Reservation> Reservations { get; set; } = new();
    public List<Invoice> Invoices { get; set; } = new();
}
