using Hotel.Application.Interfaces;
using Hotel.Domain.Entities;

namespace Hotel.Application.Services;

public class CheckInService : ICheckInService
{
    private readonly IReservationRepository _reservationRepo;
    private readonly IRoomRepository _roomRepo;
    private readonly IGenericRepository<Invoice> _invoiceRepo;
    private readonly IGenericRepository<InvoiceLine> _invoiceLineRepo;

    public CheckInService(IReservationRepository reservationRepo, IRoomRepository roomRepo, IGenericRepository<Invoice> invoiceRepo, IGenericRepository<InvoiceLine> invoiceLineRepo)
    {
        _reservationRepo = reservationRepo;
        _roomRepo = roomRepo;
        _invoiceRepo = invoiceRepo;
        _invoiceLineRepo = invoiceLineRepo;
    }

    public async Task CheckInAsync(Guid reservationId, int roomId)
    {
        var res = await _reservationRepo.GetByIdAsync(reservationId) ?? throw new ArgumentException("Reservation not found");
        var room = await _roomRepo.GetByIdAsync(roomId) as Room ?? throw new ArgumentException("Room not found");

        // basic check
        if (room.Status != RoomStatus.Available) throw new InvalidOperationException("Room not available");

        // assign room and mark occupied
        res.RoomId = roomId;
        res.Status = ReservationStatus.CheckedIn;
        _reservationRepo.Update(res);

        room.Status = RoomStatus.Occupied;
        _roomRepo.Update(room);

        // create initial invoice line for room nights
        var invoice = new Invoice { ClientId = res.ClientId, TotalAmount = 0 };
        await _invoiceRepo.AddAsync(invoice);
        await _invoiceRepo.SaveChangesAsync();

        var roomCharge = new InvoiceLine
        {
            InvoiceId = invoice.Id,
            Description = $"Room {room.Number} ({res.Nights} nights)",
            Amount = room.PricePerNight * res.Nights
        };
        await _invoiceLineRepo.AddAsync(roomCharge);

        // update invoice total
        invoice.TotalAmount = roomCharge.Amount;
        _invoiceRepo.Update(invoice);

        await _invoiceRepo.SaveChangesAsync();
    }
}
