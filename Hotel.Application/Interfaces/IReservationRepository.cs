using Hotel.Domain.Entities;

namespace Hotel.Application.Interfaces;

/// <summary>
/// Repository spécifique pour les réservations.
/// </summary>
public interface IReservationRepository : IGenericRepository<Reservation>
{
    /// <summary>
    /// Récupère toutes les réservations dans une plage de dates.
    /// </summary>
    Task<IEnumerable<Reservation>> GetByDateRangeAsync(DateTime start, DateTime end);

    /// <summary>
    /// Récupère une réservation à partir de son numéro unique.
    /// </summary>
    Task<Reservation?> GetByReservationNumberAsync(string number);
    IQueryable<Reservation> Query();

    /// <summary>
    /// Vérifie si une chambre a des réservations qui se chevauchent.
    /// </summary>
    /// <param name="roomId">Identifiant de la chambre.</param>
    /// <param name="startDate">Date de début souhaitée.</param>
    /// <param name="nights">Nombre de nuits.</param>
    /// <param name="excludeReservationId">Optionnel : exclure une réservation existante (pour mise à jour).</param>
    /// <returns>True si un chevauchement existe, false sinon.</returns>
    Task<bool> HasOverlapAsync(Guid roomId, DateTime startDate, int nights, Guid? excludeReservationId = null);

    /// <summary>
    /// Récupère une liste paginée de réservations.
    /// </summary>
    /// <param name="page">Numéro de page (1-based).</param>
    /// <param name="pageSize">Nombre d’éléments par page.</param>
    Task<List<Reservation>> ListAsync(int page, int pageSize);
}
