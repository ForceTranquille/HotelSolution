namespace Hotel.Domain.Entities;

public class InvoiceLine
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid InvoiceId { get; set; }
    public Invoice Invoice { get; set; } = null!;

    public string Description { get; set; } = null!;
    public decimal Amount { get; set; }
}
