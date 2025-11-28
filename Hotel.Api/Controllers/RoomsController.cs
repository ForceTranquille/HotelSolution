using Hotel.Application.Interfaces;
using Hotel.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hotel.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    private readonly IRoomRepository _roomRepo;

    public RoomsController(IRoomRepository roomRepo)
    {
        _roomRepo = roomRepo;
    }

    // ------------------- 1. Récupérer toutes les chambres -------------------
    [HttpGet]
    public async Task<IActionResult> GetAllRooms()
    {
        var rooms = await _roomRepo.ListAsync();
        return Ok(rooms);
    }

    // ------------------- 2. Récupérer une chambre par Id -------------------
    [HttpGet("{id}")]
    public async Task<IActionResult> GetRoom(int id)
    {
        var room = await _roomRepo.GetByIdAsync(id);
        if (room == null) return NotFound();
        return Ok(room);
    }

    // ------------------- 3. Récupérer les chambres disponibles -------------------
    [HttpGet("available")]
    public async Task<IActionResult> GetAvailableRooms([FromQuery] AvailableRoomsRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        if (request.Start.Date > request.End.Date)
            return BadRequest("Start date must be before or equal to end date");

        var rooms = await _roomRepo.GetAvailableRoomsAsync(request.Start, request.End, request.Type);
        return Ok(rooms);
    }

    // ------------------- 4. Créer une nouvelle chambre -------------------
    [HttpPost]
    public async Task<IActionResult> CreateRoom([FromBody] CreateRoomDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var room = new Room
        {
            Number = dto.Number,           // obligatoire
            Type = dto.Type,
            PricePerNight = dto.PricePerNight,
            Description = dto.Description
        };

        await _roomRepo.AddAsync(room);
        await _roomRepo.SaveChangesAsync();

        return CreatedAtAction(nameof(GetRoom), new { id = room.Id }, room);
    }

    // ------------------- 5. Mettre à jour une chambre -------------------
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateRoom(int id, [FromBody] UpdateRoomDto dto)
    {
        var room = await _roomRepo.GetByIdAsync(id);
        if (room == null) return NotFound();

        room.Number = dto.Number;       // obligatoire
        room.Type = dto.Type;
        room.PricePerNight = dto.PricePerNight;
        room.Description = dto.Description;

        _roomRepo.Update(room);
        await _roomRepo.SaveChangesAsync();

        return NoContent();
    }

    // ------------------- 6. Supprimer une chambre -------------------
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRoom(int id)
    {
        var room = await _roomRepo.GetByIdAsync(id);
        if (room == null) return NotFound();

        _roomRepo.Delete(room);
        await _roomRepo.SaveChangesAsync();

        return NoContent();
    }
}

// ------------------- DTO pour filtrer les chambres disponibles -------------------
public class AvailableRoomsRequest
{
    [Required]
    public DateTime Start { get; set; }

    [Required]
    public DateTime End { get; set; }

    public string? Type { get; set; }
}

// ------------------- DTO pour création d'une chambre -------------------
public class CreateRoomDto
{
    [Required]
    public string Number { get; set; } = null!;   // obligatoire

    [Required]
    public string Type { get; set; } = null!;

    [Range(0, 10000)]
    public decimal PricePerNight { get; set; }

    public string? Description { get; set; }
}

// ------------------- DTO pour mise à jour d'une chambre -------------------
public class UpdateRoomDto
{
    [Required]
    public string Number { get; set; } = null!;   // obligatoire

    [Required]
    public string Type { get; set; } = null!;

    [Range(0, 10000)]
    public decimal PricePerNight { get; set; }

    public string? Description { get; set; }
}
