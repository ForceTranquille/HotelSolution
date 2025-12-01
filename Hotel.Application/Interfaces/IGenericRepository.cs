namespace Hotel.Application.Interfaces;

/// <summary>
/// Interface générique pour un repository.
/// Fournit les opérations CRUD de base pour une entité.
/// </summary>
/// <typeparam name="T">Type de l'entité</typeparam>
public interface IGenericRepository<T> where T : class
{
    /// <summary>
    /// Récupère une entité par son identifiant.
    /// </summary>
    Task<T?> GetByIdAsync(object id);

    /// <summary>
    /// Liste toutes les entités.
    /// </summary>
    Task<IEnumerable<T>> ListAsync();

    /// <summary>
    /// Ajoute une nouvelle entité.
    /// </summary>
    Task AddAsync(T entity);

    /// <summary>
    /// Met à jour une entité existante.
    /// </summary>
    void Update(T entity);

    /// <summary>
    /// Supprime une entité.
    /// </summary>
    void Delete(T entity);

    /// <summary>
    /// Persiste les changements dans la base de données.
    /// </summary>
    Task SaveChangesAsync();
}
