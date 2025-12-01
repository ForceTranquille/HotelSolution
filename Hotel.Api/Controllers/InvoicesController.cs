using Hotel.Application.DTOs;
using Hotel.Application.DTOs.Billing;
using Hotel.Application.Interfaces;
using Hotel.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Api.Controllers
{
    // ====================== INVOICES CONTROLLER ======================
    [ApiController]
    [Route("api/[controller]")]
    public class InvoicesController(IInvoiceRepository invoiceRepo, ILogger<InvoicesController> logger) : ControllerBase
    {
        // ---------------------- Dépendances injectées ----------------------
        private readonly IInvoiceRepository _invoiceRepo = invoiceRepo;
        private readonly ILogger<InvoicesController> _logger = logger;

        // ---------------------- Helper DTO ----------------------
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
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                // 1️⃣ Créer la facture
                var invoice = new Invoice
                {
                    ClientId = dto.ClientId,
                    CreatedAt = DateTime.UtcNow,
                    TotalAmount = dto.TotalAmount,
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
    }
}
