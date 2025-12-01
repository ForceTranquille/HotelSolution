using System;

namespace Hotel.Application.Interfaces
{
    public interface ICheckInService
    {
        /// <summary>
        /// Effectue le check-in d'une réservation dans une chambre donnée.
        /// </summary>
        /// <param name="reservationId">ID de la réservation</param>
        /// <param name="roomId">ID de la chambre assignée</param>
        Task CheckInAsync(Guid reservationId, int roomId);
    }
}
