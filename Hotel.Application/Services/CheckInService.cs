using Hotel.Application.Interfaces;
using Hotel.Domain.Entities;
using Hotel.Domain.Enums;

namespace Hotel.Application.Services;

public class CheckInService(
    IReservationRepository reservationRepo,
    IRoomRepository roomRepo,
    IGenericRepository<Invoice> invoiceRepo,
    IGenericRepository<InvoiceLine> invoiceLineRepo) : ICheckInService
{
    private readonly IReservationRepository _reservationRepo = reservationRepo;
    private readonly IRoomRepository _roomRepo = roomRepo;
    private readonly IGenericRepository<Invoice> _invoiceRepo = invoiceRepo;
    private readonly IGenericRepository<InvoiceLine> _invoiceLineRepo = invoiceLineRepo;

    public async Task CheckInAsync(Guid reservationId, int roomId)
    {
        // --- 1. Load Reservation ---
        var reservation = await _reservationRepo.GetByIdAsync(reservationId)
            ?? throw new ArgumentException("Reservation not found");

        // --- 2. Load Room ---
        var room = await _roomRepo.GetByIdAsync(roomId)
            ?? throw new ArgumentException("Room not found");

        // --- 3. Validate room availability ---
        if (room.Status != RoomStatus.Available)
            throw new InvalidOperationException("Room not available");

        // --- 4. Assign room to reservation ---
        reservation.RoomId = room.Id;
        reservation.Status = ReservationStatus.CheckedIn;
        _reservationRepo.Update(reservation);

        // --- 5. Mark room as occupied ---
        room.Status = RoomStatus.Occupied;
        _roomRepo.Update(room);

        // --- 6. Create invoice for this stay ---
        var invoice = new Invoice
        {
            ClientId = reservation.ClientId,
            TotalAmount = 0
        };

        await _invoiceRepo.AddAsync(invoice);
        await _invoiceRepo.SaveChangesAsync(); // needed to retrieve invoice.Id

        // --- 7. Create invoice line (room charge) ---
        var roomLine = new InvoiceLine
        {
            InvoiceId = invoice.Id,
            Description = $"Room {room.Number} ({reservation.Nights} nights)",
            Amount = room.PricePerNight * reservation.Nights
        };

        await _invoiceLineRepo.AddAsync(roomLine);

        // --- 8. Update invoice total ---
        invoice.TotalAmount = roomLine.Amount;
        _invoiceRepo.Update(invoice);

        await _invoiceRepo.SaveChangesAsync();
    }
}
