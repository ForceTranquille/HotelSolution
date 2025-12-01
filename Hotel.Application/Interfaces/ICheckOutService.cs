namespace Hotel.Application.Interfaces;

public interface ICheckOutService
{
    /// <summary>
    /// Effectue le check-out d'une réservation. 
    /// Peut inclure une référence de paiement si applicable.
    /// </summary>
    /// <param name="reservationId">ID de la réservation à clôturer</param>
    /// <param name="paymentReference">Référence du paiement (facultatif)</param>
    Task CheckoutAsync(Guid reservationId, string? paymentReference = null);
}
