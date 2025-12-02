using Hotel.Domain.Entities;
using System;

namespace Hotel.Application.DTOs.Billing
{
    public class InvoiceResponseDto
    {
        public Guid Id { get; set; }
        public Guid ClientId { get; set; }
        public Guid? ReservationId { get; set; }
        public DateTime CreatedAt { get; set; }
        public decimal TotalAmount { get; set; }
        public bool IsPaid { get; set; }

        public InvoiceResponseDto(Invoice invoice)
        {
            Id = invoice.Id;
            ClientId = invoice.ClientId;
            ReservationId = invoice.ReservationId;
            CreatedAt = invoice.CreatedAt;
            TotalAmount = invoice.TotalAmount;
            IsPaid = invoice.IsPaid;
        }
    }
}
