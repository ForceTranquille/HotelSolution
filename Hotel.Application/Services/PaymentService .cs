using Hotel.Application.DTOs.Billing.Payments;
using Hotel.Application.Interfaces;
using Hotel.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Hotel.Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _repo;

        public PaymentService(IPaymentRepository repo)
        {
            _repo = repo;
        }

        public async Task<PaymentResponseDto> CreateAsync(CreatePaymentDto dto)
        {
            var payment = new Payment
            {
                Amount = dto.Amount,
                PaidAt = dto.PaidAt ?? DateTime.UtcNow,
                InvoiceId = dto.InvoiceId
            };


            await _repo.AddAsync(payment);
            await _repo.SaveChangesAsync();

            return new PaymentResponseDto(payment);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var payment = await _repo.GetByIdAsync(id);
            if (payment == null) return false;

            _repo.Delete(payment);
            await _repo.SaveChangesAsync();
            return true;
        }

        public async Task<List<PaymentResponseDto>> GetAllAsync()
        {
            var list = await _repo.ListAsync();
            return list.ToList().ConvertAll(p => new PaymentResponseDto(p));
        }

        public async Task<PaymentResponseDto?> GetByIdAsync(Guid id)
        {
            var payment = await _repo.GetByIdAsync(id);
            if (payment == null) return null;

            return new PaymentResponseDto(payment);
        }

        public async Task<PaymentResponseDto> UpdateAsync(Guid id, UpdatePaymentDto dto)
        {
            var payment = await _repo.GetByIdAsync(id);
            if (payment == null) throw new Exception("Payment not found");

            payment.Amount = dto.Amount;
            payment.PaidAt = dto.PaidAt;

            await _repo.SaveChangesAsync();

            return new PaymentResponseDto(payment);
        }
    }
}
