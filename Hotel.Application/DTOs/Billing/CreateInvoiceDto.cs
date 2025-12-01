using Hotel.Domain.Entities;
using System;
using System.ComponentModel.DataAnnotations;

namespace Hotel.Application.DTOs.Billing
{

    // DTO pour créer une facture
    public class CreateInvoiceDto
    {
        public Guid ClientId { get; set; }
        public decimal TotalAmount { get; set; }
        public bool IsPaid { get; set; }
    }
}