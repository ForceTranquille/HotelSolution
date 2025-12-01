using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Application.DTOs.Billing.Payments
{
    // DTO pour créer un paiement
    public record CreatePaymentDto(
        Guid InvoiceId,
        decimal Amount,
        string? PaymentReference
    );

}
