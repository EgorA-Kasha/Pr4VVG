namespace Pr4VVG_API.DTOs;

public struct CartLine
{
    public Product Product;
    public int Count;
}

public struct CartLineNew
{
    public int Count;
}

public struct OrderLine(Models.OrderItem item)
{
    public Product Product = new(item.Product);
    public int Count = item.Quantity;
    public decimal Price = item.UnitPrice;
}

public struct PickupPoint(Models.PickupPoint pickupPoint)
{
    public int Id = pickupPoint.Id;
    public string Name = pickupPoint.Name;
    public string Address = pickupPoint.Address;
    public bool IsActive = pickupPoint.IsActive;
}

public struct PickupPointNew
{
    public string Name;
    public string Address;
}

public struct PickupPointPatch
{
    [NotNullIfSpecified]
    public Optional<string> Name;
    [NotNullIfSpecified]
    public Optional<string> Address;
    public Optional<bool> IsActive;
}

public record struct OrderStatus(string Name);

public record struct DeliveryMethod(string Name);

public struct Order(Models.Order order)
{
    public int Id = order.Id;
    public User User = new(order.User);
    public DateTime CreatedAt = order.CreatedAt;
    public decimal TotalPrice = (decimal)order.TotalPrice;
    public DeliveryMethod DeliveryMethod = new(order.DeliveryMethod.Name);
    public string? DeliveryAddress = order.DeliveryAddress;
    public PickupPoint? PickupPoint = order.PickupPoint != null ? new PickupPoint(order.PickupPoint) : null;
    public OrderStatus Status = new(order.Status.Name);
    public IList<OrderLine> Products = order.OrderItems.Select(i => new OrderLine(i)).ToList();
}

public struct OrderNew
{
    public bool FromCart;
    public IList<CartLine> Products;
    public DeliveryMethod DeliveryMethod;
    public string? DeliveryAddress;
    public int? PickupPoint;
}

public struct OrderPatch
{
    [NotNullIfSpecified]
    public Optional<string> Status;
}
