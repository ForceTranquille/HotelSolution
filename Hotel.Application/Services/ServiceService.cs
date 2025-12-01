using Hotel.Application.Interfaces;
using Hotel.Domain.Entities;
using Hotel.Application.DTOs.Services;

namespace Hotel.Application.Services
{
    public class ServiceService(IServiceRepository repo) : IServiceService
    {
        private readonly IServiceRepository _repo = repo;

        public async Task<ServiceResponseDto> CreateAsync(CreateServiceDto dto)
        {
            var entity = new Service
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price
            };

            await _repo.AddAsync(entity);
            await _repo.SaveChangesAsync();

            return new ServiceResponseDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description,
                Price = entity.Price
            };
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return false;

            _repo.Delete(entity);       // <-- utiliser Delete au lieu de Remove
            await _repo.SaveChangesAsync();
            return true;
        }


        public async Task<List<ServiceResponseDto>> GetAllAsync()
        {
            var list = await _repo.ListAsync();
            return list.Select(s => new ServiceResponseDto
            {
                Id = s.Id,
                Name = s.Name,
                Description = s.Description,
                Price = s.Price
            }).ToList();
        }

        public async Task<ServiceResponseDto?> GetByIdAsync(Guid id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return null;

            return new ServiceResponseDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description,
                Price = entity.Price
            };
        }

        public async Task<ServiceResponseDto> UpdateAsync(Guid id, UpdateServiceDto dto)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) throw new Exception("Service not found");

            entity.Name = dto.Name;
            entity.Description = dto.Description;
            entity.Price = dto.Price;

            await _repo.SaveChangesAsync();

            return new ServiceResponseDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description,
                Price = entity.Price
            };
        }
    }
}
