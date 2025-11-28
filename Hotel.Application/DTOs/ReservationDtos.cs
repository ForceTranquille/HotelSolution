namespace Hotel.Application.DTOs;

public record CreateReservationDto(Guid ClientId, DateTime StartDate, int Nights, int? PreferredRoomId);
public record ReservationResultDto(Guid Id, string ReservationNumber, Guid ClientId, int? RoomId, DateTime StartDate, int Nights, string Status);
