namespace Hotel.Domain.Entities;

public class Payment
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid InvoiceId { get; set; }
    public Invoice Invoice { get; set; } = null!;

    public DateTime PaidAt { get; set; } = DateTime.UtcNow;
    public decimal Amount { get; set; }

    public string? PaymentReference { get; set; } // bank auth code
}
