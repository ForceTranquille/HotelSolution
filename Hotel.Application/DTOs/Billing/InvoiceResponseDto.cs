using Hotel.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Application.DTOs.Billing
{
    public class InvoiceResponseDto(Invoice invoice)
    {
        public Guid Id { get; set; } = invoice.Id;
        public Guid ClientId { get; set; } = invoice.ClientId;
        public DateTime CreatedAt { get; set; } = invoice.CreatedAt;
        public decimal TotalAmount { get; set; } = invoice.TotalAmount;
        public bool IsPaid { get; set; } = invoice.IsPaid;
    }
}
