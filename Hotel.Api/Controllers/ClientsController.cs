using Microsoft.AspNetCore.Authorization;
using Hotel.Application.DTOs;
using Hotel.Application.DTOs.Clients;
using Hotel.Application.DTOs.Reservations;
using Hotel.Application.DTOs.Billing;
using Hotel.Application.DTOs.Billing.Payments;
using Hotel.Application.Interfaces;
using Hotel.Domain.Entities;
using Hotel.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Api.Controllers
{
    // ====================== CLIENTS CONTROLLER ======================
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ClientsController(IClientRepository clientRepo, ILogger<ClientsController> logger) : ControllerBase
    {
        private readonly IClientRepository _clientRepo = clientRepo;
        private readonly ILogger<ClientsController> _logger = logger;

        // ---------------------- Helper DTO ----------------------
        private static ClientResponseDto ToDto(Client client) => new()
        {
            Id = client.Id,
            FullName = client.FullName,
            Email = client.Email,
            Phone = client.Phone
        };

        // Vérifie si un email existe déjà (optionnellement en excluant un Id)
        private async Task<bool> EmailExistsAsync(string? email, Guid? excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            var existing = await _clientRepo.GetByEmailAsync(email);
            return existing != null && existing.Id != excludeId;
        }

        // ---------------------- GET ALL ----------------------
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var clients = await _clientRepo.ListAsync();
                return Ok(clients.Select(ToDto));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching clients");
                return StatusCode(500, "Internal server error");
            }
        }

        // ---------------------- GET BY ID ----------------------
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            try
            {
                var client = await _clientRepo.GetByIdAsync(id);
                if (client == null) return NotFound($"Client {id} not found.");
                return Ok(ToDto(client));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching client {ClientId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // ---------------------- CREATE ----------------------
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateClientDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                if (await EmailExistsAsync(dto.Email)) return BadRequest("Email already exists.");

                var client = new Client
                {
                    FullName = dto.FullName,
                    Email = dto.Email,
                    Phone = dto.Phone
                };

                await _clientRepo.AddAsync(client);
                await _clientRepo.SaveChangesAsync();

                _logger.LogInformation("Created client {ClientId}", client.Id);
                return CreatedAtAction(nameof(Get), new { id = client.Id }, ToDto(client));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating client");
                return StatusCode(500, "Internal server error");
            }
        }

        // ---------------------- UPDATE ----------------------
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateClientDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var client = await _clientRepo.GetByIdAsync(id);
                if (client == null) return NotFound($"Client {id} not found.");

                if (await EmailExistsAsync(dto.Email, id)) return BadRequest("Email already exists.");

                client.FullName = dto.FullName;
                client.Email = dto.Email;
                client.Phone = dto.Phone;

                _clientRepo.Update(client);
                await _clientRepo.SaveChangesAsync();

                _logger.LogInformation("Updated client {ClientId}", id);
                return Ok(ToDto(client));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating client {ClientId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // ---------------------- DELETE ----------------------
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var client = await _clientRepo.GetByIdAsync(id);
                if (client == null) return NotFound($"Client {id} not found.");

                _clientRepo.Delete(client);
                await _clientRepo.SaveChangesAsync();

                _logger.LogInformation("Deleted client {ClientId}", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting client {ClientId}", id);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
