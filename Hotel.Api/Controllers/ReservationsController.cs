using Microsoft.AspNetCore.Mvc;
using Hotel.Application.Interfaces;
using Hotel.Domain.Entities;

namespace Hotel.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    private readonly IReservationRepository _reservationRepo;
    private readonly IRoomRepository _roomRepo;
    private readonly IClientRepository _clientRepo;

    public ReservationsController(IReservationRepository reservationRepo, IRoomRepository roomRepo, IClientRepository clientRepo)
    {
        _reservationRepo = reservationRepo;
        _roomRepo = roomRepo;
        _clientRepo = clientRepo;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateReservationDto dto)
    {
        var client = await _clientRepo.GetByIdAsync(dto.ClientId);
        if (client == null) return BadRequest("Client not found");

        // simple availability check
        var conflicts = await _reservationRepo.GetByDateRangeAsync(dto.StartDate, dto.StartDate.AddDays(dto.Nights));
        if (dto.PreferredRoomId.HasValue && conflicts.Any(r => r.RoomId == dto.PreferredRoomId.Value))
            return BadRequest("Room not available");

        var reservation = new Reservation
        {
            ClientId = dto.ClientId,
            StartDate = dto.StartDate,
            Nights = dto.Nights,
            RoomId = dto.PreferredRoomId
        };

        await _reservationRepo.AddAsync(reservation);
        await _reservationRepo.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = reservation.Id }, reservation);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var res = await _reservationRepo.GetByIdAsync(id);
        if (res == null) return NotFound();
        return Ok(res);
    }
}

public record CreateReservationDto(Guid ClientId, DateTime StartDate, int Nights, int? PreferredRoomId);

