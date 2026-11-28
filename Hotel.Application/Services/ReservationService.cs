using Hotel.Application.DTOs.Reservations;
using Hotel.Application.Interfaces;
using Hotel.Domain.Entities;
using Hotel.Domain.Enums;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Hotel.Application.Services
{
    public class ReservationService : IReservationService
    {
        private readonly IReservationRepository _reservationRepo;
        private readonly IClientRepository _clientRepo;
        private readonly IRoomRepository _roomRepo;

        public ReservationService(
            IReservationRepository reservationRepo,
            IClientRepository clientRepo,
            IRoomRepository roomRepo)
        {
            _reservationRepo = reservationRepo;
            _clientRepo = clientRepo;
            _roomRepo = roomRepo;
        }

        public async Task<ReservationResultDto> CreateReservationAsync(CreateReservationDto dto)
        {
            if (dto.Nights <= 0)
                throw new ArgumentException("Nights must be greater than zero");

            // Vérifier que le client existe
            var client = await _clientRepo.GetByIdAsync(dto.ClientId);
            if (client == null)
                throw new ArgumentException("Client not found");

            // Récupérer toutes les réservations qui chevauchent la période demandée
            var conflicts = await _reservationRepo.GetByDateRangeAsync(dto.StartDate, dto.StartDate.AddDays(dto.Nights));

            Guid? roomIdToAssign = null;

            if (dto.PreferredRoomId.HasValue)
            {
                var preferredRoom = await _roomRepo.GetByIdAsync(dto.PreferredRoomId.Value);
                if (preferredRoom == null)
                    throw new ArgumentException("Preferred room does not exist");

                // Vérifier si la chambre est déjà prise pour ces dates
                bool roomTaken = conflicts.Any(r =>
                    r.RoomId == preferredRoom.Id && r.Overlaps(dto.StartDate, dto.Nights));

                if (roomTaken)
                    throw new InvalidOperationException("Preferred room is not available");

                roomIdToAssign = preferredRoom.Id;
            }
            else
            {
                // Trouver la première chambre disponible
                var allRooms = await _roomRepo.ListAsync();
                var freeRoom = allRooms.FirstOrDefault(r =>
                    !conflicts.Any(c => c.RoomId == r.Id && c.Overlaps(dto.StartDate, dto.Nights)));

                if (freeRoom == null)
                    throw new InvalidOperationException("No available rooms for the selected dates");

                roomIdToAssign = freeRoom.Id;
            }

            // Créer la réservation
            var reservation = new Reservation
            {
                ClientId = dto.ClientId,
                RoomId = roomIdToAssign,
                StartDate = dto.StartDate,
                Nights = dto.Nights,
                Status = ReservationStatus.Booked
            };

            await _reservationRepo.AddAsync(reservation);
            await _reservationRepo.SaveChangesAsync();

            // Retourner un DTO propre
            return new ReservationResultDto(reservation);
        }

        public async Task<ReservationResultDto?> GetReservationAsync(Guid id)
        {
            var reservation = await _reservationRepo.GetByIdAsync(id);
            if (reservation == null) return null;

            return new ReservationResultDto(reservation);
        }

        public async Task CancelReservationAsync(Guid id)
        {
            var reservation = await _reservationRepo.GetByIdAsync(id)
                ?? throw new ArgumentException("Reservation not found");

            reservation.Status = ReservationStatus.Cancelled;
            _reservationRepo.Update(reservation);
            await _reservationRepo.SaveChangesAsync();
        }

        public async Task<IEnumerable<ReservationResultDto>> GetReservationsByRangeAsync(DateTime start, DateTime end)
        {
            var reservations = await _reservationRepo.GetByDateRangeAsync(start, end);
            return reservations.Select(r => new ReservationResultDto(r));
        }
    }
}
