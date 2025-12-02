using System;
using System.ComponentModel.DataAnnotations;

namespace Hotel.Application.DTOs.Billing
{
    public class CreateInvoiceDto
    {
        [Required]
        public Guid ClientId { get; set; }

        public Guid? ReservationId { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        public decimal TotalAmount { get; set; }

        public bool IsPaid { get; set; } = false;
    }
}
