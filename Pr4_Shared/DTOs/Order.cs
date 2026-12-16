using System;
using System.Collections.Generic;

namespace Pr4.Common.DTOs
{

    public struct CartLine
    {
        public Product Product { get; set; }
        public int Count { get; set; }
    }

    public struct CartLineNew
    {
        public int Count;
    }

    public struct OrderLine
    {
        public Product Product { get; set; }
        public int Count { get; set; }
        public decimal Price { get; set; }
    }

    public struct PickupPoint
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public bool IsActive { get; set; }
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
        public int Id { get; set; }
        public User User { get; set; }
        public DateTime CreatedAt { get; set; }
        public decimal TotalPrice { get; set; }
        public string DeliveryMethod { get; set; }
        public string? DeliveryAddress { get; set; }
        public PickupPoint? PickupPoint { get; set; }
        public string Status { get; set; }
        public IList<OrderLine> Products { get; set; }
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