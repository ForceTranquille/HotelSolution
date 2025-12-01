namespace Hotel.Application.Interfaces;

/// <summary>
/// Service pour générer des rapports financiers ou statistiques.
/// </summary>
public interface IReportService
{
    /// <summary>
    /// Calcule le chiffre d'affaires total pour un mois donné.
    /// </summary>
    /// <param name="year">Année (ex : 2025)</param>
    /// <param name="month">Mois (1 à 12)</param>
    /// <returns>Le chiffre d'affaires total pour le mois spécifié.</returns>
    Task<decimal> GetMonthlyRevenueAsync(int year, int month);
}
