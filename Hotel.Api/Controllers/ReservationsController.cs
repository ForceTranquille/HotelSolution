using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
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

    public ReservationsController(
        IReservationRepository reservationRepo,
        IRoomRepository roomRepo,
        IClientRepository clientRepo)
    {
        _reservationRepo = reservationRepo;
        _roomRepo = roomRepo;
        _clientRepo = clientRepo;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateReservationDto dto)
    {
        // Validation automatique du DTO
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var client = await _clientRepo.GetByIdAsync(dto.ClientId);
        if (client == null) return BadRequest("Client not found");

        // Vérification disponibilité chambre
        var conflicts = await _reservationRepo.GetByDateRangeAsync(
            dto.StartDate, dto.StartDate.AddDays(dto.Nights));

        if (dto.PreferredRoomId.HasValue)
        {
            // Vérifie que la chambre demandée n'est pas occupée pendant toute la période
            bool roomTaken = conflicts.Any(r =>
                r.RoomId == dto.PreferredRoomId.Value &&
                DateRangesOverlap(dto.StartDate, dto.StartDate.AddDays(dto.Nights),
                                  r.StartDate, r.StartDate.AddDays(r.Nights))
            );

            if (roomTaken)
                return BadRequest("Room not available for the selected dates");
        }

        var reservation = new Reservation
        {
            ClientId = dto.ClientId,
            StartDate = dto.StartDate,
            Nights = dto.Nights,
            RoomId = dto.PreferredRoomId
        };

        await _reservationRepo.AddAsync(reservation);
        await _reservationRepo.SaveChangesAsync();

        var response = new ReservationResponseDto
        {
            Id = reservation.Id,
            ClientId = reservation.ClientId,
            StartDate = reservation.StartDate,
            Nights = reservation.Nights,
            RoomId = reservation.RoomId
        };

        return CreatedAtAction(nameof(Get), new { id = reservation.Id }, response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var res = await _reservationRepo.GetByIdAsync(id);
        if (res == null) return NotFound();

        var dto = new ReservationResponseDto
        {
            Id = res.Id,
            ClientId = res.ClientId,
            StartDate = res.StartDate,
            Nights = res.Nights,
            RoomId = res.RoomId
        };

        return Ok(dto);
    }

    // ------------------- Méthode utilitaire pour chevauchement de dates -------------------
    private bool DateRangesOverlap(DateTime startA, DateTime endA, DateTime startB, DateTime endB)
    {
        return startA < endB && startB < endA;
    }
}

// ------------------- DTO pour la création -------------------
public record CreateReservationDto(
    [Required(ErrorMessage = "ClientId is required")]
    Guid ClientId,

    [Required(ErrorMessage = "StartDate is required")]
    [FutureDate(ErrorMessage = "StartDate must be today or in the future")]
    DateTime StartDate,

    [Range(1, 365, ErrorMessage = "Nights must be between 1 and 365")]
    int Nights,

    int? PreferredRoomId
);

// ------------------- DTO pour la réponse -------------------
public class ReservationResponseDto
{
    public Guid Id { get; set; }
    public Guid ClientId { get; set; }
    public DateTime StartDate { get; set; }
    public int Nights { get; set; }
    public int? RoomId { get; set; }
}

// ------------------- Attribut de validation pour date future -------------------
public class FutureDateAttribute : ValidationAttribute
{
    public override bool IsValid(object value)
    {
        if (value is DateTime date)
            return date.Date >= DateTime.Today;

        return false;
    }
}
