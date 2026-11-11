namespace Pr4VVG_API.DTOs;

public struct CartLine
{
    public Product Product;
    public int Count;
}

public struct CartLineNew
{
    public int Product;
    public int Count;
}

public struct OrderLine
{
    public Product Product;
    public int Count;
    public decimal Price;
}

public struct PickupPoint
{
    public int Id;
    public string Name;
    public string Address;
    public bool IsActive;
}

public struct PickupPointNew
{
    public string Name;
    public string Address;
}

// todo PickupPointPatch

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

// todo OrderPatch
