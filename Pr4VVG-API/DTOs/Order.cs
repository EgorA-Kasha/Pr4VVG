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

public struct OrderLine
{
    public Product Product;
    public int Count;
    public decimal Price;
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

public struct Order
{
    public int Id;
    public User User;
    public DateTime CreatedAt;
    public decimal TotalPrice;
    public DeliveryMethod DeliveryMethod;
    public string? DeliveryAddress;
    public PickupPoint? PickupPoint;
    public OrderStatus Status;
    public IList<OrderLine> Products;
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
