using Hotel.Application.DTOs;
using Hotel.Application.DTOs.Reservations;

namespace Hotel.Application.Interfaces;

/// <summary>
/// Service métier pour gérer les réservations.
/// </summary>
public interface IReservationService
{
    /// <summary>
    /// Crée une nouvelle réservation.
    /// </summary>
    /// <param name="dto">DTO contenant les informations de la réservation.</param>
    /// <returns>DTO de résultat avec les informations de la réservation créée.</returns>
    Task<ReservationResultDto> CreateReservationAsync(CreateReservationDto dto);

    /// <summary>
    /// Récupère une réservation par son identifiant.
    /// </summary>
    /// <param name="id">Identifiant de la réservation.</param>
    /// <returns>DTO de la réservation, ou null si elle n’existe pas.</returns>
    Task<ReservationResultDto?> GetReservationAsync(Guid id);

    /// <summary>
    /// Annule une réservation existante.
    /// </summary>
    /// <param name="id">Identifiant de la réservation à annuler.</param>
    Task CancelReservationAsync(Guid id);

    /// <summary>
    /// Récupère toutes les réservations dans une plage de dates.
    /// </summary>
    /// <param name="start">Date de début de la plage.</param>
    /// <param name="end">Date de fin de la plage.</param>
    /// <returns>Liste de DTOs des réservations.</returns>
    Task<IEnumerable<ReservationResultDto>> GetReservationsByRangeAsync(DateTime start, DateTime end);
}
