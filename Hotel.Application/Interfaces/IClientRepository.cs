namespace Hotel.Application.Interfaces;

using Hotel.Domain.Entities;

/// <summary>
/// Spécialisation du repository générique pour les clients.
/// </summary>
public interface IClientRepository : IGenericRepository<Client>
{
    /// <summary>
    /// Récupère un client par son email.
    /// </summary>
    /// <param name="email">Adresse email du client</param>
    /// <returns>Le client correspondant ou null si non trouvé</returns>
    Task<Client?> GetByEmailAsync(string email);
}
