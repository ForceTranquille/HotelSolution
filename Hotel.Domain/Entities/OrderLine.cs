namespace Hotel.Domain.Entities;

public class OrderLine
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid RestaurantOrderId { get; set; }
    public RestaurantOrder RestaurantOrder { get; set; } = null!;

    public string ItemName { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }

    public decimal LineTotal => UnitPrice * Quantity;
}
