namespace Hotel.Domain.Entities;

public class RestaurantOrder
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid? ClientId { get; set; }
    public Client? Client { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool ChargedToRoom { get; set; } = false;

    public List<OrderLine> Lines { get; set; } = new();
    public bool IsClosed { get; set; } = false;
}
