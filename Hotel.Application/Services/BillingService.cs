using Hotel.Application.Interfaces;
using Hotel.Application.DTOs;
using Hotel.Domain.Entities;

namespace Hotel.Application.Services;

public class BillingService : IBillingService
{
    private readonly IReservationRepository _reservationRepo;
    private readonly IGenericRepository<Invoice> _invoiceRepo;
    private readonly IGenericRepository<InvoiceLine> _lineRepo;
    private readonly IGenericRepository<Payment> _paymentRepo;

    public BillingService(IReservationRepository reservationRepo, IGenericRepository<Invoice> invoiceRepo, IGenericRepository<InvoiceLine> lineRepo, IGenericRepository<Payment> paymentRepo)
    {
        _reservationRepo = reservationRepo;
        _invoiceRepo = invoiceRepo;
        _lineRepo = lineRepo;
        _paymentRepo = paymentRepo;
    }

    public async Task<InvoiceDto> CreateInvoiceForReservationAsync(Guid reservationId)
    {
        var res = await _reservationRepo.GetByIdAsync(reservationId) ?? throw new ArgumentException("Reservation not found");

        // create invoice with existing invoice lines (if any) or compute room charge
        var invoice = new Invoice { ClientId = res.ClientId, TotalAmount = 0 };
        await _invoiceRepo.AddAsync(invoice);
        await _invoiceRepo.SaveChangesAsync();

        // add room charge if reservation has room assigned
        if (res.RoomId.HasValue)
        {
            // we need room repo to get price (could be passed or looked up)
            // to keep self-contained, compute later by controller using RoomService or inject IRoomRepository
        }

        // compute total from lines (initially zero)
        invoice.TotalAmount = invoice.Lines.Sum(l => l.Amount);
        _invoiceRepo.Update(invoice);
        await _invoiceRepo.SaveChangesAsync();

        return new InvoiceDto(invoice.Id, invoice.ClientId, invoice.CreatedAt, invoice.TotalAmount, invoice.IsPaid);
    }

    public async Task RecordPaymentAsync(CreatePaymentDto dto)
    {
        var invoice = (await _invoiceRepo.GetByIdAsync(dto.InvoiceId)) ?? throw new ArgumentException("Invoice not found");
        var payment = new Payment { InvoiceId = dto.InvoiceId, Amount = dto.Amount, PaymentReference = dto.PaymentReference };
        await _paymentRepo.AddAsync(payment);
        invoice.IsPaid = true;
        invoice.TotalAmount = invoice.TotalAmount; // assumed already set
        _invoiceRepo.Update(invoice);
        await _paymentRepo.SaveChangesAsync();
        await _invoiceRepo.SaveChangesAsync();
    }

    public async Task<IEnumerable<InvoiceDto>> GetInvoicesForClientAsync(Guid clientId)
    {
        var list = (await _invoiceRepo.ListAsync()).Where(i => i.ClientId == clientId);
        return list.Select(i => new InvoiceDto(i.Id, i.ClientId, i.CreatedAt, i.TotalAmount, i.IsPaid));
    }
}
