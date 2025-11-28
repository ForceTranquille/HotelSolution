namespace Hotel.Application.Interfaces;

public interface ICheckOutService
{
    Task CheckoutAsync(Guid reservationId, string? paymentReference = null);
}
