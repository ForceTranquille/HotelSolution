using Hotel.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Application.DTOs.Billing
{
    public class InvoiceResponseDto
    {
        public Guid Id { get; set; }
        public Guid ClientId { get; set; }
        public decimal TotalAmount { get; set; }
        public bool IsPaid { get; set; }
        public DateTime CreatedAt { get; set; }

        public InvoiceResponseDto() { }

        public InvoiceResponseDto(Invoice invoice)
        {
            Id = invoice.Id;
            ClientId = invoice.ClientId;
            TotalAmount = invoice.TotalAmount;
            IsPaid = invoice.IsPaid;
            CreatedAt = invoice.CreatedAt;
        }
    }

    
}