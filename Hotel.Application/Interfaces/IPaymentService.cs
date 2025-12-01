using Hotel.Application.DTOs.Billing;
using Hotel.Application.DTOs.Billing.Payments;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Hotel.Application.Interfaces
{
    public interface IPaymentService
    {
        Task<List<PaymentResponseDto>> GetAllAsync();
        Task<PaymentResponseDto?> GetByIdAsync(Guid id);
        Task<PaymentResponseDto> CreateAsync(CreatePaymentDto dto);
        Task<PaymentResponseDto> UpdateAsync(Guid id, UpdatePaymentDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
