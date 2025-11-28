namespace Hotel.Application.Interfaces;

public interface ICheckInService
{
    Task CheckInAsync(Guid reservationId, int roomId);
}
