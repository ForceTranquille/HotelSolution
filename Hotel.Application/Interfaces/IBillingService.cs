using Hotel.Application.DTOs.Billing;
using Hotel.Application.DTOs.Billing.Payments;

namespace Hotel.Application.Interfaces;

public interface IBillingService
{
    Task<InvoiceResponseDto> CreateInvoiceForReservationAsync(Guid reservationId);
    Task RecordPaymentAsync(CreatePaymentDto dto);
    Task<IEnumerable<InvoiceResponseDto>> GetInvoicesForClientAsync(Guid clientId);
}
