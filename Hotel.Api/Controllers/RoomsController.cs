using Microsoft.AspNetCore.Authorization;
using Hotel.Application.DTOs;
using Hotel.Application.Interfaces;
using Hotel.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hotel.Api.Controllers
{
    // ====================== ROOMS CONTROLLER ======================
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class RoomsController : ControllerBase
    {
        private readonly IRoomRepository _roomRepo;

        public RoomsController(IRoomRepository roomRepo)
        {
            _roomRepo = roomRepo;
        }

        // ---------------------- GET ALL ROOMS ----------------------
        [HttpGet]
        public async Task<IActionResult> GetAllRooms()
        {
            var rooms = await _roomRepo.ListAsync();
            return Ok(rooms.Select(r => new RoomResponseDto(r)));
        }

        // ---------------------- GET ROOM BY ID ----------------------
        [HttpGet("{id}")]
        public async Task<IActionResult> GetRoom(Guid id)
        {
            var room = await _roomRepo.GetByIdAsync(id);
            if (room == null) return NotFound();
            return Ok(new RoomResponseDto(room));
        }

        // ---------------------- GET AVAILABLE ROOMS ----------------------
        [HttpGet("available")]
        public async Task<IActionResult> GetAvailableRooms([FromQuery] AvailableRoomsRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (request.Start.Date > request.End.Date)
                return BadRequest("Start date must be before or equal to end date");

            var rooms = await _roomRepo.GetAvailableRoomsAsync(request.Start, request.End, request.Type);
            return Ok(rooms.Select(r => new RoomResponseDto(r)));
        }

        // ---------------------- CREATE ROOM ----------------------
        [HttpPost]
        public async Task<IActionResult> CreateRoom([FromBody] CreateRoomDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existing = await _roomRepo.GetByNumberAsync(dto.Number);
            if (existing != null) return BadRequest("Room number already exists");

            var room = new Room
            {
                Number = dto.Number,
                Type = dto.Type,
                PricePerNight = dto.PricePerNight,
                Description = dto.Description
            };

            await _roomRepo.AddAsync(room);
            await _roomRepo.SaveChangesAsync();

            return CreatedAtAction(nameof(GetRoom), new { id = room.Id }, new RoomResponseDto(room));
        }

        // ---------------------- UPDATE ROOM ----------------------
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRoom(Guid id, [FromBody] UpdateRoomDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var room = await _roomRepo.GetByIdAsync(id);
            if (room == null) return NotFound();

            var existing = await _roomRepo.GetByNumberAsync(dto.Number);
            if (existing != null && existing.Id != id)
                return BadRequest("Room number already exists");

            room.Number = dto.Number;
            room.Type = dto.Type;
            room.PricePerNight = dto.PricePerNight;
            room.Description = dto.Description;

            _roomRepo.Update(room);
            await _roomRepo.SaveChangesAsync();

            return NoContent();
        }

        // ---------------------- DELETE ROOM ----------------------
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRoom(Guid id)
        {
            var room = await _roomRepo.GetByIdAsync(id);
            if (room == null) return NotFound();

            _roomRepo.Delete(room);
            await _roomRepo.SaveChangesAsync();
            return NoContent();
        }
    }

    // ====================== DTOs ======================
    public class AvailableRoomsRequest
    {
        [Required] public DateTime Start { get; set; }
        [Required] public DateTime End { get; set; }
        public string? Type { get; set; }
    }

    public class CreateRoomDto
    {
        [Required] public string Number { get; set; } = null!;
        [Required] public string Type { get; set; } = null!;
        [Range(0, 10000)] public decimal PricePerNight { get; set; }
        public string? Description { get; set; }
    }

    public class UpdateRoomDto
    {
        [Required] public string Number { get; set; } = null!;
        [Required] public string Type { get; set; } = null!;
        [Range(0, 10000)] public decimal PricePerNight { get; set; }
        public string? Description { get; set; }
    }

    public class RoomResponseDto
    {
        public Guid Id { get; set; }
        public string Number { get; set; } = null!;
        public string Type { get; set; } = null!;
        public decimal PricePerNight { get; set; }
        public string? Description { get; set; }

        public RoomResponseDto(Room room)
        {
            Id = room.Id;
            Number = room.Number;
            Type = room.Type;
            PricePerNight = room.PricePerNight;
            Description = room.Description;
        }
    }
}
