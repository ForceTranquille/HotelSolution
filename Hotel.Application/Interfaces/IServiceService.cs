using Hotel.Application.Services;
using Hotel.Application.DTOs.Services; // <- doit contenir ServiceResponseDto, CreateServiceDto, UpdateServiceDto

namespace Hotel.Application.Interfaces
{
    public interface IServiceService
    {
        Task<List<ServiceResponseDto>> GetAllAsync();
        Task<ServiceResponseDto?> GetByIdAsync(Guid id);
        Task<ServiceResponseDto> CreateAsync(CreateServiceDto dto);
        Task<ServiceResponseDto> UpdateAsync(Guid id, UpdateServiceDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
