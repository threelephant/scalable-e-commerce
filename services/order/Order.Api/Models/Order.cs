namespace Order.Api.Models;

public class OrderEntity
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Created;
    public decimal Total { get; set; }
    public string Currency { get; set; } = "USD";
    public Guid? PaymentId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation property
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}

public enum OrderStatus
{
    Created,
    InventoryReserved,
    PaymentPending,
    Confirmed,
    PaymentFailed,
    ReservationFailed,
    Cancelled
}
