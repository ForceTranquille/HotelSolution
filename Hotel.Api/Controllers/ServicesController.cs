using Microsoft.AspNetCore.Authorization;
using Hotel.Application.Services;
using Hotel.Application.Interfaces;
using Hotel.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hotel.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ServicesController(
        IServiceRepository serviceRepo,
        ILogger<ServicesController> logger
    ) : ControllerBase
    {
        private readonly IServiceRepository _serviceRepo = serviceRepo;
        private readonly ILogger<ServicesController> _logger = logger;

        // ---------------------- Helper DTO ----------------------
        private static ServiceResponseDto ToDto(Service service) => new(service);

        // ---------------------- GET ALL SERVICES ----------------------
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var services = await _serviceRepo.ListAsync();
                return Ok(services.Select(ToDto));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching services");
                return StatusCode(500, "Internal server error");
            }
        }

        // ---------------------- GET SERVICE BY ID ----------------------
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            try
            {
                var service = await _serviceRepo.GetByIdAsync(id);
                if (service == null)
                    return NotFound($"Service {id} not found.");

                return Ok(ToDto(service));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching service {ServiceId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // ---------------------- CREATE SERVICE ----------------------
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateServiceDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                // Vérifier si un service avec le même nom existe
                var existing = await _serviceRepo.GetByNameAsync(dto.Name);
                if (existing != null)
                    return BadRequest("Service with the same name already exists.");

                var service = new Service
                {
                    Name = dto.Name,
                    Description = dto.Description,
                    Price = dto.Price
                };

                await _serviceRepo.AddAsync(service);
                await _serviceRepo.SaveChangesAsync();

                _logger.LogInformation("Created service {ServiceId}", service.Id);

                return CreatedAtAction(nameof(Get), new { id = service.Id }, ToDto(service));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating service");
                return StatusCode(500, "Internal server error");
            }
        }

        // ---------------------- UPDATE SERVICE ----------------------
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateServiceDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var service = await _serviceRepo.GetByIdAsync(id);
                if (service == null)
                    return NotFound($"Service {id} not found.");

                var existing = await _serviceRepo.GetByNameAsync(dto.Name);
                if (existing != null && existing.Id != id)
                    return BadRequest("Service with the same name already exists.");

                service.Name = dto.Name;
                service.Description = dto.Description;
                service.Price = dto.Price;

                _serviceRepo.Update(service);
                await _serviceRepo.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating service {ServiceId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // ---------------------- DELETE SERVICE ----------------------
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var service = await _serviceRepo.GetByIdAsync(id);
                if (service == null)
                    return NotFound($"Service {id} not found.");

                _serviceRepo.Delete(service);
                await _serviceRepo.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting service {ServiceId}", id);
                return StatusCode(500, "Internal server error");
            }
        }
    }

    // ---------------------- DTOs ----------------------
    public class CreateServiceDto
    {
        [Required] public string Name { get; set; } = null!;
        public string? Description { get; set; }
        [Range(0, 10000)] public decimal Price { get; set; }
    }

    public class UpdateServiceDto
    {
        [Required] public string Name { get; set; } = null!;
        public string? Description { get; set; }
        [Range(0, 10000)] public decimal Price { get; set; }
    }

    public class ServiceResponseDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public decimal Price { get; set; }

        public ServiceResponseDto(Service service)
        {
            Id = service.Id;
            Name = service.Name;
            Description = service.Description;
            Price = service.Price;
        }
    }
}
