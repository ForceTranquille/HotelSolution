namespace Hotel.Application.DTOs;

public record CreatePaymentDto(Guid InvoiceId, decimal Amount, string? PaymentReference);
public record InvoiceDto(Guid Id, Guid ClientId, DateTime CreatedAt, decimal TotalAmount, bool IsPaid);
