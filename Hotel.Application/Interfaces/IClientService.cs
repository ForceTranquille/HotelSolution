using Hotel.Domain.Entities;

namespace Hotel.Application.Interfaces;

/// <summary>
/// Service métier pour gérer les clients.
/// </summary>
public interface IClientService
{
    /// <summary>
    /// Crée un nouveau client.
    /// </summary>
    /// <param name="client">Client à créer</param>
    /// <returns>Le client créé avec son Id</returns>
    Task<Client> CreateClientAsync(Client client);

    /// <summary>
    /// Récupère un client par son Id.
    /// </summary>
    /// <param name="id">Identifiant du client</param>
    /// <returns>Le client correspondant ou null si non trouvé</returns>
    Task<Client?> GetClientAsync(Guid id);

    /// <summary>
    /// Récupère un client par son email.
    /// </summary>
    /// <param name="email">Adresse email du client</param>
    /// <returns>Le client correspondant ou null si non trouvé</returns>
    Task<Client?> GetByEmailAsync(string email);
}
