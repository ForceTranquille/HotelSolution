using Hotel.Application.DTOs.Services;

namespace Hotel.Application.Interfaces
{
    public interface IServiceOrderService
    {
        Task<List<ServiceOrderResponseDto>> GetAllAsync();
        Task<ServiceOrderResponseDto?> GetByIdAsync(Guid id);
        Task<ServiceOrderResponseDto> CreateAsync(CreateServiceOrderDto dto);
        Task<ServiceOrderResponseDto> UpdateAsync(Guid id, UpdateServiceOrderDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
