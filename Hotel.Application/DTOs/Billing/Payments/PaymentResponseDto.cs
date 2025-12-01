using Hotel.Domain.Entities;

namespace Hotel.Application.DTOs.Billing.Payments
{
    public class PaymentResponseDto
    {
        public Guid Id { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaidAt { get; set; }
        public Guid InvoiceId { get; set; }
        public string? PaymentReference { get; set; }

        // ✔ Ajoute ce constructeur vide pour permettre l'initialisation avec { ... }
        public PaymentResponseDto() { }

        public PaymentResponseDto(Payment payment)
        {
            Id = payment.Id;
            Amount = payment.Amount;
            PaidAt = payment.PaidAt;
            InvoiceId = payment.InvoiceId;
            PaymentReference = payment.PaymentReference;
        }
    }
}
