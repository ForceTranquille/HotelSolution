using Microsoft.AspNetCore.Authorization;
using Hotel.Application.Services;
using Hotel.Application.Interfaces;
using Hotel.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ServiceOrdersController(
        IServiceOrderRepository serviceOrderRepo,
        IServiceRepository serviceRepo,
        ILogger<ServiceOrdersController> logger
    ) : ControllerBase
    {
        private readonly IServiceOrderRepository _serviceOrderRepo = serviceOrderRepo;
        private readonly IServiceRepository _serviceRepo = serviceRepo;
        private readonly ILogger<ServiceOrdersController> _logger = logger;

        // ---------------------- Helper DTO ----------------------
        private static ServiceOrderResponseDto ToDto(ServiceOrder order) => new(order);

        // ---------------------- GET ALL SERVICE ORDERS ----------------------
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var orders = await _serviceOrderRepo.ListAsync();
                return Ok(orders.Select(ToDto));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching service orders");
                return StatusCode(500, "Internal server error");
            }
        }

        // ---------------------- GET SERVICE ORDER BY ID ----------------------
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            try
            {
                var order = await _serviceOrderRepo.GetByIdAsync(id);
                if (order == null)
                    return NotFound($"Service order {id} not found.");

                return Ok(ToDto(order));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching service order {ServiceOrderId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // ---------------------- CREATE SERVICE ORDER ----------------------
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateServiceOrderDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                // Vérifier que le service existe
                var service = await _serviceRepo.GetByIdAsync(dto.ServiceId);
                if (service == null)
                    return BadRequest("Service not found.");

                // Créer la commande
                var order = new ServiceOrder
                {
                    ReservationId = dto.ReservationId,
                    ServiceId = dto.ServiceId,
                    Quantity = dto.Quantity,
                    TotalPrice = service.Price * dto.Quantity // calcul du total
                };

                await _serviceOrderRepo.AddAsync(order);
                await _serviceOrderRepo.SaveChangesAsync();

                _logger.LogInformation("Created service order {ServiceOrderId} for reservation {ReservationId}", order.Id, dto.ReservationId);

                return Ok(ToDto(order));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating service order for reservation {ReservationId}", dto.ReservationId);
                return StatusCode(500, "Internal server error");
            }
        }

        // ---------------------- UPDATE SERVICE ORDER ----------------------
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateServiceOrderDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var order = await _serviceOrderRepo.GetByIdAsync(id);
                if (order == null) return NotFound();

                var service = await _serviceRepo.GetByIdAsync(dto.ServiceId);
                if (service == null) return BadRequest("Service not found.");

                order.ServiceId = dto.ServiceId;
                order.Quantity = dto.Quantity;
                order.TotalPrice = service.Price * dto.Quantity;

                _serviceOrderRepo.Update(order);
                await _serviceOrderRepo.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating service order {ServiceOrderId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // ---------------------- DELETE SERVICE ORDER ----------------------
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var order = await _serviceOrderRepo.GetByIdAsync(id);
                if (order == null) return NotFound();

                _serviceOrderRepo.Delete(order);
                await _serviceOrderRepo.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting service order {ServiceOrderId}", id);
                return StatusCode(500, "Internal server error");
            }
        }
    }

    // ---------------------- DTOs ----------------------
    public class CreateServiceOrderDto
    {
        public Guid ReservationId { get; set; }
        public Guid ServiceId { get; set; }
        public int Quantity { get; set; }
    }

    public class UpdateServiceOrderDto
    {
        public Guid ServiceId { get; set; }
        public int Quantity { get; set; }
    }

    public class ServiceOrderResponseDto
    {
        public Guid Id { get; set; }
        public Guid ReservationId { get; set; }
        public Guid ServiceId { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }

        public ServiceOrderResponseDto(ServiceOrder order)
        {
            Id = order.Id;
            ReservationId = order.ReservationId;
            ServiceId = order.ServiceId;
            Quantity = order.Quantity;
            TotalPrice = order.TotalPrice;
        }
    }
}
