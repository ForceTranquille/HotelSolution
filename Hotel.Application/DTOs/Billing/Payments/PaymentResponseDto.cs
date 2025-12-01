namespace Hotel.Application.DTOs.Billing.Payments
{
    public class PaymentResponseDto
    {
        public Guid Id { get; set; }
        public Guid InvoiceId { get; set; }
        public decimal Amount { get; set; }
        public string? PaymentReference { get; set; }
        public DateTime PaidAt { get; set; }
    }
}
