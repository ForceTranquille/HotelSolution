using Hotel.Application.DTOs;

namespace Hotel.Application.Interfaces;

public interface IBillingService
{
    Task<InvoiceDto> CreateInvoiceForReservationAsync(Guid reservationId);
    Task RecordPaymentAsync(CreatePaymentDto dto);
    Task<IEnumerable<InvoiceDto>> GetInvoicesForClientAsync(Guid clientId);
}
