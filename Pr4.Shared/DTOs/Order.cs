using System;
using System.Collections.Generic;

namespace Pr4.Common.DTOs
{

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

    public struct PickupPointPatch
    {
        [NotNullIfSpecified]
        public Optional<string> Name;
        [NotNullIfSpecified]
        public Optional<string> Address;
        public Optional<bool> IsActive;
    }

    public struct Order
    {
        public int Id;
        public User User;
        public DateTime CreatedAt;
        public decimal TotalPrice;
        public string DeliveryMethod;
        public string? DeliveryAddress;
        public PickupPoint? PickupPoint;
        public string Status;
        public IList<OrderLine> Products;
    }

    public struct OrderNew
    {
        public bool FromCart;
        public IList<CartLine> Products;
        public string DeliveryMethod;
        public string? DeliveryAddress;
        public int? PickupPoint;
    }

    public struct OrderPatch
    {
        [NotNullIfSpecified]
        public Optional<string> Status;
    }
}