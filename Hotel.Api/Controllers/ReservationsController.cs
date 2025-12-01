using Hotel.Application.DTOs;
using Hotel.Application.DTOs.Reservations;
using Hotel.Application.Interfaces;
using Hotel.Domain.Entities;
using Hotel.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Api.Controllers
{
    // ====================== RESERVATIONS CONTROLLER ======================
    [ApiController]
    [Route("api/[controller]")]
    public class ReservationsController(
        IReservationRepository reservationRepo,
        IRoomRepository roomRepo,
        IClientRepository clientRepo,
        ILogger<ReservationsController> logger) : ControllerBase
    {
        // ---------------------- Dépendances injectées ----------------------
        private readonly IReservationRepository _reservationRepo = reservationRepo;
        private readonly IRoomRepository _roomRepo = roomRepo;
        private readonly IClientRepository _clientRepo = clientRepo;
        private readonly ILogger<ReservationsController> _logger = logger;

        // ---------------------- Helper DTO ----------------------
        private static ReservationResponseDto ToDto(Reservation r) => new(r);

        // ---------------------- CREATE RESERVATION ----------------------
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateReservationDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                // 1️⃣ Vérifier si le client existe
                var client = await _clientRepo.GetByIdAsync(dto.ClientId);
                if (client == null)
                    return NotFound($"Client with ID {dto.ClientId} not found.");

                Room? assignedRoom = null;

                // 2️⃣ Vérifier si une chambre préférée est demandée
                if (dto.PreferredRoomId.HasValue)
                {
                    Guid preferredRoomId = dto.PreferredRoomId.Value;
                    var room = await _roomRepo.GetByIdAsync(preferredRoomId);
                    if (room == null)
                        return NotFound($"Preferred room with ID {preferredRoomId} does not exist.");

                    bool roomTaken = await _reservationRepo.HasOverlapAsync(preferredRoomId, dto.StartDate, dto.Nights);
                    if (roomTaken)
                        return BadRequest("Preferred room is not available for the selected dates.");

                    assignedRoom = room;
                }
                else
                {
                    // 3️⃣ Sinon, assigner la première chambre disponible
                    var allRooms = await _roomRepo.ListAsync();
                    foreach (var room in allRooms)
                    {
                        bool available = !await _reservationRepo.HasOverlapAsync(room.Id, dto.StartDate, dto.Nights);
                        if (available)
                        {
                            assignedRoom = room;
                            break;
                        }
                    }

                    if (assignedRoom == null)
                        return BadRequest("No available rooms for the selected dates.");
                }

                // 4️⃣ Créer la réservation
                var reservation = new Reservation
                {
                    ClientId = dto.ClientId,
                    RoomId = assignedRoom?.Id,
                    StartDate = dto.StartDate,
                    Nights = dto.Nights,
                    Status = ReservationStatus.Booked
                };

                await _reservationRepo.AddAsync(reservation);
                await _reservationRepo.SaveChangesAsync();

                _logger.LogInformation("Created reservation {ReservationId} for client {ClientId}", reservation.Id, dto.ClientId);

                return CreatedAtAction(nameof(Get), new { id = reservation.Id }, ToDto(reservation));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating reservation for client {ClientId}", dto.ClientId);
                return StatusCode(500, "Internal server error");
            }
        }

        // ---------------------- GET RESERVATION BY ID ----------------------
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            try
            {
                var res = await _reservationRepo.GetByIdAsync(id);
                if (res == null) return NotFound();

                return Ok(ToDto(res));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching reservation {ReservationId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // ---------------------- UPDATE RESERVATION ----------------------
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateReservationDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var res = await _reservationRepo.GetByIdAsync(id);
                if (res == null) return NotFound();

                // Mettre à jour les dates et le statut
                res.StartDate = dto.StartDate;
                res.Nights = dto.Nights;
                res.Status = dto.Status;

                // Si l'utilisateur souhaite changer de chambre
                if (dto.RoomId.HasValue)
                {
                    Guid roomId = dto.RoomId.Value;
                    var room = await _roomRepo.GetByIdAsync(roomId);
                    if (room == null)
                        return NotFound($"Room with ID {roomId} does not exist.");

                    bool hasConflict = await _reservationRepo.HasOverlapAsync(
                        roomId,
                        dto.StartDate,
                        dto.Nights,
                        excludeReservationId: id
                    );

                    if (hasConflict)
                        return BadRequest("Room is not available for the selected dates.");

                    res.RoomId = roomId;
                }

                _reservationRepo.Update(res);
                await _reservationRepo.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating reservation {ReservationId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // ---------------------- DELETE RESERVATION ----------------------
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var res = await _reservationRepo.GetByIdAsync(id);
                if (res == null) return NotFound();

                _reservationRepo.Delete(res);
                await _reservationRepo.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting reservation {ReservationId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // ---------------------- GET ALL RESERVATIONS ----------------------
        [HttpGet]
        public async Task<IActionResult> GetAll(int page = 1, int pageSize = 50)
        {
            try
            {
                var list = await _reservationRepo.ListAsync(page, pageSize);
                return Ok(list.Select(ToDto));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching reservations");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
