using Hotel.Application.Interfaces;
using Hotel.Application.DTOs;
using Hotel.Domain.Entities;

namespace Hotel.Application.Services;

public class ReservationService : IReservationService
{
    private readonly IReservationRepository _reservationRepo;
    private readonly IClientRepository _clientRepo;
    private readonly IRoomRepository _roomRepo;

    public ReservationService(IReservationRepository reservationRepo, IClientRepository clientRepo, IRoomRepository roomRepo)
    {
        _reservationRepo = reservationRepo;
        _clientRepo = clientRepo;
        _roomRepo = roomRepo;
    }

    public async Task<ReservationResultDto> CreateReservationAsync(CreateReservationDto dto)
    {
        var client = await _clientRepo.GetByIdAsync(dto.ClientId);
        if (client == null) throw new ArgumentException("Client not found");

        // simple availability check — prefered room
        var conflicts = await _reservationRepo.GetByDateRangeAsync(dto.StartDate, dto.StartDate.AddDays(dto.Nights));
        if (dto.PreferredRoomId.HasValue && conflicts.Any(r => r.RoomId == dto.PreferredRoomId.Value && r.Status != ReservationStatus.Cancelled))
            throw new InvalidOperationException("Preferred room unavailable");

        var reservation = new Reservation
        {
            ClientId = dto.ClientId,
            StartDate = dto.StartDate,
            Nights = dto.Nights,
            RoomId = dto.PreferredRoomId
        };

        await _reservationRepo.AddAsync(reservation);
        await _reservationRepo.SaveChangesAsync();

        return new ReservationResultDto(reservation.Id, reservation.ReservationNumber, reservation.ClientId, reservation.RoomId, reservation.StartDate, reservation.Nights, reservation.Status.ToString());
    }

    public async Task<ReservationResultDto?> GetReservationAsync(Guid id)
    {
        var r = await _reservationRepo.GetByIdAsync(id);
        if (r == null) return null;
        return new ReservationResultDto(r.Id, r.ReservationNumber, r.ClientId, r.RoomId, r.StartDate, r.Nights, r.Status.ToString());
    }

    public async Task CancelReservationAsync(Guid id)
    {
        var r = await _reservationRepo.GetByIdAsync(id) ?? throw new ArgumentException("Reservation not found");
        r.Status = ReservationStatus.Cancelled;
        _reservationRepo.Update(r);
        await _reservationRepo.SaveChangesAsync();
    }

    public async Task<IEnumerable<ReservationResultDto>> GetReservationsByRangeAsync(DateTime start, DateTime end)
    {
        var list = await _reservationRepo.GetByDateRangeAsync(start, end);
        return list.Select(r => new ReservationResultDto(r.Id, r.ReservationNumber, r.ClientId, r.RoomId, r.StartDate, r.Nights, r.Status.ToString()));
    }
}
