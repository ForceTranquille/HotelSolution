using Microsoft.AspNetCore.Authorization;
using Hotel.Application.DTOs;
using Hotel.Application.DTOs.Billing.Payments;
using Hotel.Application.Interfaces;
using Hotel.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Api.Controllers
{
    // ====================== PAYMENTS CONTROLLER ======================
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController(
        IPaymentRepository paymentRepo,
        IInvoiceRepository invoiceRepo,
        ILogger<PaymentsController> logger) : ControllerBase
    {
        // ---------------------- Dépendances injectées ----------------------
        private readonly IPaymentRepository _paymentRepo = paymentRepo;
        private readonly IInvoiceRepository _invoiceRepo = invoiceRepo;
        private readonly ILogger<PaymentsController> _logger = logger;

        // ---------------------- Helper DTO ----------------------
        private static PaymentResponseDto ToDto(Payment payment)
        {
            return new PaymentResponseDto
            {
                Id = payment.Id,
                InvoiceId = payment.InvoiceId,
                Amount = payment.Amount,
                PaymentReference = payment.PaymentReference,
                PaidAt = payment.PaidAt
            };
        }

        // ---------------------- GET ALL PAYMENTS ----------------------
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var payments = await _paymentRepo.ListAsync();
                return Ok(payments.Select(ToDto));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching payments");
                return StatusCode(500, "Internal server error");
            }
        }

        // ---------------------- GET PAYMENTS BY INVOICE ----------------------
        [HttpGet("invoice/{invoiceId}")]
        public async Task<IActionResult> GetByInvoice(Guid invoiceId)
        {
            try
            {
                var payments = await _paymentRepo.GetByInvoiceIdAsync(invoiceId);
                return Ok(payments.Select(ToDto));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching payments for invoice {InvoiceId}", invoiceId);
                return StatusCode(500, "Internal server error");
            }
        }

        // ---------------------- CREATE PAYMENT ----------------------
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePaymentDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                // 1️⃣ Vérifier que la facture existe
                var invoice = await _invoiceRepo.GetByIdAsync(dto.InvoiceId);
                if (invoice == null)
                    return BadRequest("Invoice not found.");

                // 2️⃣ Créer le paiement
                var payment = new Payment
                {
                    InvoiceId = dto.InvoiceId,
                    Amount = dto.Amount,
                    PaymentReference = dto.PaymentReference,
                    PaidAt = DateTime.UtcNow
                };

                await _paymentRepo.AddAsync(payment);

                // 3️⃣ Mettre à jour le statut de la facture si nécessaire
                var totalPaid = (await _paymentRepo.GetByInvoiceIdAsync(dto.InvoiceId))
                    .Sum(p => p.Amount);

                if (totalPaid >= invoice.TotalAmount)
                {
                    invoice.IsPaid = true;
                    _invoiceRepo.Update(invoice);
                }

                await _paymentRepo.SaveChangesAsync();
                await _invoiceRepo.SaveChangesAsync();

                _logger.LogInformation("Created payment {PaymentId} for invoice {InvoiceId}", payment.Id, dto.InvoiceId);

                return Ok(ToDto(payment));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating payment for invoice {InvoiceId}", dto.InvoiceId);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
