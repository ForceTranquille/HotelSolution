using Hotel.Application.DTOs.Services;
using Hotel.Application.Interfaces;
using Hotel.Domain.Entities;

namespace Hotel.Application.Services
{
    public class ServiceOrderService(IServiceOrderRepository repo) : IServiceOrderService
    {
        private readonly IServiceOrderRepository _repo = repo;

        public async Task<ServiceOrderResponseDto> CreateAsync(CreateServiceOrderDto dto)
        {
            var entity = new ServiceOrder
            {
                ServiceId = dto.ServiceId,
                ReservationId = dto.ReservationId,
                Quantity = dto.Quantity
            };

            await _repo.AddAsync(entity);
            await _repo.SaveChangesAsync();

            return new ServiceOrderResponseDto
            {
                Id = entity.Id,
                ServiceId = entity.ServiceId,
                ReservationId = entity.ReservationId,
                Quantity = entity.Quantity
            };
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return false;

            _repo.Delete(entity);
            await _repo.SaveChangesAsync();
            return true;
        }

        public async Task<List<ServiceOrderResponseDto>> GetAllAsync()
        {
            var list = await _repo.ListAsync();
            return list.Select(s => new ServiceOrderResponseDto
            {
                Id = s.Id,
                ServiceId = s.ServiceId,
                ReservationId = s.ReservationId,
                Quantity = s.Quantity
            }).ToList();
        }

        public async Task<ServiceOrderResponseDto?> GetByIdAsync(Guid id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return null;

            return new ServiceOrderResponseDto
            {
                Id = entity.Id,
                ServiceId = entity.ServiceId,
                ReservationId = entity.ReservationId,
                Quantity = entity.Quantity
            };
        }

        public async Task<ServiceOrderResponseDto> UpdateAsync(Guid id, UpdateServiceOrderDto dto)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) throw new Exception("ServiceOrder not found");

            entity.ServiceId = dto.ServiceId;
            entity.ReservationId = dto.ReservationId;
            entity.Quantity = dto.Quantity;

            await _repo.SaveChangesAsync();

            return new ServiceOrderResponseDto
            {
                Id = entity.Id,
                ServiceId = entity.ServiceId,
                ReservationId = entity.ReservationId,
                Quantity = entity.Quantity
            };
        }
    }
}
