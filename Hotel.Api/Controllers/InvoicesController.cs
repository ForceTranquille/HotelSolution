using Microsoft.AspNetCore.Authorization;
using Hotel.Application.DTOs;
using Hotel.Application.DTOs.Billing;
using Hotel.Application.Interfaces;
using Hotel.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class InvoicesController : ControllerBase
    {
        private readonly IInvoiceRepository _invoiceRepo;
        private readonly IClientRepository _clientRepo;
        private readonly IReservationRepository _reservationRepo;
        private readonly ILogger<InvoicesController> _logger;

        public InvoicesController(
            IInvoiceRepository invoiceRepo,
            IClientRepository clientRepo,
            IReservationRepository reservationRepo,
            ILogger<InvoicesController> logger)
        {
            _invoiceRepo = invoiceRepo ?? throw new ArgumentNullException(nameof(invoiceRepo));
            _clientRepo = clientRepo ?? throw new ArgumentNullException(nameof(clientRepo));
            _reservationRepo = reservationRepo ?? throw new ArgumentNullException(nameof(reservationRepo));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        // Helper: Convert Invoice to DTO
        private static InvoiceResponseDto ToDto(Invoice invoice) => new(invoice);

        // ---------------------- GET ALL INVOICES ----------------------
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var invoices = await _invoiceRepo.ListAsync();
                return Ok(invoices.Select(ToDto));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching invoices");
                return StatusCode(500, "Internal server error");
            }
        }

        // ---------------------- GET INVOICE BY ID ----------------------
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            try
            {
                var invoice = await _invoiceRepo.GetByIdAsync(id);
                if (invoice == null)
                    return NotFound($"Invoice {id} not found.");

                return Ok(ToDto(invoice));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching invoice {InvoiceId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // ---------------------- CREATE INVOICE ----------------------
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateInvoiceDto dto)
        {
            if (dto == null)
                return BadRequest("Invoice DTO cannot be null.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                // Vérifier que le client existe
                var client = await _clientRepo.GetByIdAsync(dto.ClientId);
                if (client == null)
                    return NotFound($"Client {dto.ClientId} not found.");

                decimal totalAmount = dto.TotalAmount;

                // Optionnel : calculer total depuis réservation
                if (dto.ReservationId.HasValue)
                {
                    var reservation = await _reservationRepo.GetByIdAsync(dto.ReservationId.Value);
                    if (reservation == null)
                        return NotFound($"Reservation {dto.ReservationId.Value} not found.");

                    // Protection contre null Room
                    decimal roomPrice = reservation.Room?.PricePerNight ?? 0m;
                    totalAmount = reservation.Nights * roomPrice;
                }

                var invoice = new Invoice
                {
                    ClientId = dto.ClientId,
                    ReservationId = dto.ReservationId,
                    CreatedAt = DateTime.UtcNow,
                    TotalAmount = totalAmount,
                    IsPaid = dto.IsPaid
                };

                await _invoiceRepo.AddAsync(invoice);
                await _invoiceRepo.SaveChangesAsync();

                _logger.LogInformation("Created invoice {InvoiceId} for client {ClientId}", invoice.Id, invoice.ClientId);

                return CreatedAtAction(nameof(Get), new { id = invoice.Id }, ToDto(invoice));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating invoice for client {ClientId}", dto.ClientId);
                return StatusCode(500, "Internal server error");
            }
        }

        // ---------------------- UPDATE INVOICE ----------------------
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateInvoiceDto dto)
        {
            if (dto == null)
                return BadRequest("Invoice DTO cannot be null.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var invoice = await _invoiceRepo.GetByIdAsync(id);
                if (invoice == null)
                    return NotFound($"Invoice {id} not found.");

                var client = await _clientRepo.GetByIdAsync(dto.ClientId);
                if (client == null)
                    return NotFound($"Client {dto.ClientId} not found.");

                invoice.ClientId = dto.ClientId;
                invoice.ReservationId = dto.ReservationId;
                invoice.TotalAmount = dto.TotalAmount;
                invoice.IsPaid = dto.IsPaid;

                _invoiceRepo.Update(invoice);
                await _invoiceRepo.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating invoice {InvoiceId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // ---------------------- DELETE INVOICE ----------------------
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var invoice = await _invoiceRepo.GetByIdAsync(id);
                if (invoice == null)
                    return NotFound($"Invoice {id} not found.");

                _invoiceRepo.Delete(invoice);
                await _invoiceRepo.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting invoice {InvoiceId}", id);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
