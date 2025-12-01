using Hotel.Application.DTOs.Billing;
using Hotel.Application.DTOs.Billing.Payments;
using Hotel.Application.Interfaces;
using Hotel.Domain.Entities;

namespace Hotel.Application.Services;

public class BillingService(
    IReservationRepository reservationRepo,
    IGenericRepository<Invoice> invoiceRepo,
    IGenericRepository<InvoiceLine> lineRepo,
    IGenericRepository<Payment> paymentRepo) : IBillingService
{
    private readonly IReservationRepository _reservationRepo = reservationRepo;
    private readonly IGenericRepository<Invoice> _invoiceRepo = invoiceRepo;
    private readonly IGenericRepository<InvoiceLine> _lineRepo = lineRepo;
    private readonly IGenericRepository<Payment> _paymentRepo = paymentRepo;

    public async Task<InvoiceResponseDto> CreateInvoiceForReservationAsync(Guid reservationId)
    {
        var reservation = await _reservationRepo.GetByIdAsync(reservationId)
            ?? throw new ArgumentException("Reservation not found");

        var invoice = new Invoice
        {
            ClientId = reservation.ClientId,
            CreatedAt = DateTime.UtcNow,
            TotalAmount = 0,
            IsPaid = false
        };

        await _invoiceRepo.AddAsync(invoice);
        await _invoiceRepo.SaveChangesAsync();

        // Ligne pour la chambre
        if (reservation.RoomId.HasValue)
        {
            var line = new InvoiceLine
            {
                InvoiceId = invoice.Id,
                Description = "Room charge",
                Amount = 100m // à récupérer depuis RoomRepository
            };
            await _lineRepo.AddAsync(line);
            await _lineRepo.SaveChangesAsync();
        }

        // Calculer le total
        var lines = (await _lineRepo.ListAsync()).Where(l => l.InvoiceId == invoice.Id);
        invoice.TotalAmount = lines.Sum(l => l.Amount);

        _invoiceRepo.Update(invoice);
        await _invoiceRepo.SaveChangesAsync();

        return new InvoiceResponseDto(invoice);
    }

    public async Task RecordPaymentAsync(CreatePaymentDto dto)
    {
        var invoice = await _invoiceRepo.GetByIdAsync(dto.InvoiceId)
            ?? throw new ArgumentException("Invoice not found");

        var payment = new Payment
        {
            InvoiceId = dto.InvoiceId,
            Amount = dto.Amount,
            PaymentReference = dto.PaymentReference,
            PaidAt = DateTime.UtcNow
        };

        await _paymentRepo.AddAsync(payment);
        await _paymentRepo.SaveChangesAsync();

        // Mettre à jour le statut de la facture
        var payments = (await _paymentRepo.ListAsync()).Where(p => p.InvoiceId == dto.InvoiceId);
        var totalPaid = payments.Sum(p => p.Amount);

        if (totalPaid >= invoice.TotalAmount)
        {
            invoice.IsPaid = true;
            _invoiceRepo.Update(invoice);
            await _invoiceRepo.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<InvoiceResponseDto>> GetInvoicesForClientAsync(Guid clientId)
    {
        var invoices = (await _invoiceRepo.ListAsync())
            .Where(i => i.ClientId == clientId);

        return invoices.Select(i => new InvoiceResponseDto(i));
    }
}
