using Hotel.Application.Interfaces;
using Hotel.Domain.Entities;
using Hotel.Application.DTOs;

namespace Hotel.Application.Services;

public class CheckOutService : ICheckOutService
{
    private readonly IReservationRepository _reservationRepo;
    private readonly IRoomRepository _roomRepo;
    private readonly IGenericRepository<Invoice> _invoiceRepo;
    private readonly IGenericRepository<InvoiceLine> _invoiceLineRepo;
    private readonly IGenericRepository<Payment> _paymentRepo;

    public CheckOutService(IReservationRepository reservationRepo, IRoomRepository roomRepo,
        IGenericRepository<Invoice> invoiceRepo, IGenericRepository<InvoiceLine> invoiceLineRepo, IGenericRepository<Payment> paymentRepo)
    {
        _reservationRepo = reservationRepo;
        _roomRepo = roomRepo;
        _invoiceRepo = invoiceRepo;
        _invoiceLineRepo = invoiceLineRepo;
        _paymentRepo = paymentRepo;
    }

    public async Task CheckoutAsync(Guid reservationId, string? paymentReference = null)
    {
        var res = await _reservationRepo.GetByIdAsync(reservationId) ?? throw new ArgumentException("Reservation not found");

        // find invoice for client - naive: take most recent unpaid invoice
        var invoices = (await _invoiceRepo.ListAsync()).Where(i => i.ClientId == res.ClientId && !i.IsPaid).OrderByDescending(i => i.CreatedAt);
        var invoice = invoices.FirstOrDefault() ?? throw new InvalidOperationException("Invoice not found");

        // finalize invoice totals (already seeded room charges, but other charges may exist)
        invoice.TotalAmount = invoice.Lines.Sum(l => l.Amount);
        _invoiceRepo.Update(invoice);

        // record payment
        var payment = new Payment
        {
            InvoiceId = invoice.Id,
            Amount = invoice.TotalAmount,
            PaymentReference = paymentReference
        };
        await _paymentRepo.AddAsync(payment);

        // mark paid
        invoice.IsPaid = true;
        _invoiceRepo.Update(invoice);

        // free room
        if (res.RoomId.HasValue)
        {
            var room = await _roomRepo.GetByIdAsync(res.RoomId.Value) as Room;
            if (room != null)
            {
                room.Status = RoomStatus.Available;
                _roomRepo.Update(room);
            }
        }

        res.Status = ReservationStatus.Completed;
        _reservationRepo.Update(res);

        await _paymentRepo.SaveChangesAsync();
        await _invoiceRepo.SaveChangesAsync();
        await _reservationRepo.SaveChangesAsync();
        if (res.RoomId.HasValue) await _roomRepo.SaveChangesAsync();
    }
}
