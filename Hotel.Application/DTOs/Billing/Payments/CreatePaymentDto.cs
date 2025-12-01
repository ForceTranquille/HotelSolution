using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Application.DTOs.Billing.Payments
{
    // DTO pour créer un paiement
    public class CreatePaymentDto
    {
        public decimal Amount { get; set; }
        public DateTime? PaidAt { get; set; } = DateTime.UtcNow;
        public Guid InvoiceId { get; set; }
        public string? PaymentReference { get; set; }

    }

}
