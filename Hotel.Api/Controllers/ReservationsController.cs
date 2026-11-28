using Microsoft.AspNetCore.Authorization;
using Hotel.Application.DTOs.Reservations;
using Hotel.Application.Interfaces;
using Hotel.Domain.Entities;
using Hotel.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ReservationsController : ControllerBase
    {
        private readonly IReservationRepository _reservationRepo;
        private readonly IRoomRepository _roomRepo;
        private readonly IClientRepository _clientRepo;
        private readonly ILogger<ReservationsController> _logger;

        public ReservationsController(
            IReservationRepository reservationRepo,
            IRoomRepository roomRepo,
            IClientRepository clientRepo,
            ILogger<ReservationsController> logger)
        {
            _reservationRepo = reservationRepo;
            _roomRepo = roomRepo;
            _clientRepo = clientRepo;
            _logger = logger;
        }

        private static ReservationResponseDto ToDto(Reservation r) => new(r);

        // ------------------- CREATE -------------------
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUpdateReservationDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var client = await _clientRepo.GetByIdAsync(dto.ClientId);
                if (client == null) return NotFound($"Client {dto.ClientId} not found.");

                Room? assignedRoom = null;

                if (dto.PreferredRoomId.HasValue)
                {
                    var room = await _roomRepo.GetByIdAsync(dto.PreferredRoomId.Value);
                    if (room == null) return NotFound("Preferred room does not exist.");

                    bool taken = await _reservationRepo.HasOverlapAsync(room.Id, dto.StartDate, dto.Nights);
                    if (taken) return BadRequest("Preferred room is not available.");

                    assignedRoom = room;
                }


                else
                {
                    var allRooms = await _roomRepo.ListAsync();
                    assignedRoom = null;

                    foreach (var r in allRooms)
                    {
                        bool available = !await _reservationRepo.HasOverlapAsync(r.Id, dto.StartDate, dto.Nights);
                        if (available)
                        {
                            assignedRoom = r;
                            break;
                        }
                    }

                    if (assignedRoom == null)
                        return BadRequest("No available rooms.");
                }


                if (assignedRoom == null) return BadRequest("No available rooms.");


                var reservation = new Reservation
                {
                    ClientId = dto.ClientId,
                    RoomId = assignedRoom?.Id,
                    StartDate = dto.StartDate,
                    Nights = dto.Nights,
                    Status = Enum.TryParse<ReservationStatus>(dto.Status, out var st) ? st : ReservationStatus.Booked,
                    Price = dto.Price
                };

                await _reservationRepo.AddAsync(reservation);
                await _reservationRepo.SaveChangesAsync();

                return CreatedAtAction(nameof(Get), new { id = reservation.Id }, ToDto(reservation));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating reservation");
                return StatusCode(500, "Internal server error");
            }
        }

        // ------------------- GET BY ID -------------------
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
                _logger.LogError(ex, "Error fetching reservation");
                return StatusCode(500, "Internal server error");
            }
        }

        // ------------------- GET ALL WITH PAGINATION -------------------
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null,
            [FromQuery] string? status = null,
            [FromQuery] DateTime? dateFrom = null,
            [FromQuery] DateTime? dateTo = null
        )
        {
            try
            {
                var query = _reservationRepo.Query()
                    .Include(r => r.Client)
                    .Include(r => r.Room)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(search))
                {
                    query = query.Where(r =>
                        (r.Client != null && r.Client.FullName.Contains(search)) ||
                        (r.Room != null && r.Room.Number.ToString().Contains(search))
                    );
                }

                if (!string.IsNullOrWhiteSpace(status))
                    query = query.Where(r => r.Status.ToString() == status);

                if (dateFrom.HasValue) query = query.Where(r => r.StartDate >= dateFrom.Value);
                if (dateTo.HasValue) query = query.Where(r => r.StartDate.AddDays(r.Nights) <= dateTo.Value); // EndDate est calculé : EF Core ne peut pas le traduire en SQL

                var totalCount = await query.CountAsync();

                var results = await query
                    .OrderByDescending(r => r.StartDate)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var data = results.Select(r => new ReservationListDto
                {
                    Id = r.Id,
                    Client = r.Client?.FullName ?? "",
                    Room = r.Room?.Number ?? "",
                    StartDate = r.StartDate,
                    EndDate = r.EndDate,
                    Status = r.Status.ToString(),
                    Price = r.Price // ⚠ assure-toi que la colonne existe dans la DB
                });

                return Ok(new { data, totalCount });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching reservations");
                return StatusCode(500, ex.Message); // 🔹 retourne l’erreur réelle en dev
            }
        }


        // ------------------- UPDATE -------------------
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateReservationDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var res = await _reservationRepo.GetByIdAsync(id);
                if (res == null) return NotFound();

                res.StartDate = dto.StartDate;
                res.Nights = dto.Nights;
                res.Status = dto.Status;

                if (dto.RoomId.HasValue)
                {
                    var room = await _roomRepo.GetByIdAsync(dto.RoomId.Value);
                    if (room == null) return NotFound("Room does not exist.");

                    bool conflict = await _reservationRepo.HasOverlapAsync(room.Id, dto.StartDate, dto.Nights, id);
                    if (conflict) return BadRequest("Room not available for these dates.");

                    res.RoomId = room.Id;
                }

                _reservationRepo.Update(res);
                await _reservationRepo.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating reservation");
                return StatusCode(500, "Internal server error");
            }
        }

        // ------------------- DELETE -------------------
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
                _logger.LogError(ex, "Error deleting reservation");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
