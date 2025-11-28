using Hotel.Application.DTOs;

namespace Hotel.Application.Interfaces;

public interface IReservationService
{
    Task<ReservationResultDto> CreateReservationAsync(CreateReservationDto dto);
    Task<ReservationResultDto?> GetReservationAsync(Guid id);
    Task CancelReservationAsync(Guid id);
    Task<IEnumerable<ReservationResultDto>> GetReservationsByRangeAsync(DateTime start, DateTime end);
}
