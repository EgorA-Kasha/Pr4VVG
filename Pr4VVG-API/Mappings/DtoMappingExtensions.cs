using DTOs = Pr4.Common.DTOs;

namespace Pr4VVG_API.Mappings;

public static class DtoMappingExtensions
{
    public static DTOs.OrderLine ToDto(this Models.OrderItem item) => new()
    {
        Product = item.Product.ToDto(),
        Count = item.Quantity,
        Price = item.UnitPrice
    };

    public static DTOs.PickupPoint ToDto(this Models.PickupPoint pickupPoint) => new()
    {
        Id = pickupPoint.Id,
        Name = pickupPoint.Name,
        Address = pickupPoint.Address,
        IsActive = pickupPoint.IsActive
    };

    public static DTOs.Order ToDto(this Models.Order order) => new()
    {
        Id = order.Id,
        User = order.User.ToDto(),
        CreatedAt = order.CreatedAt,
        TotalPrice = (decimal)order.TotalPrice,
        DeliveryMethod = order.DeliveryMethod.Name,
        DeliveryAddress = order.DeliveryAddress,
        PickupPoint = order.PickupPoint != null ? order.PickupPoint.ToDto() : null,
        Status = order.Status.Name,
        Products = order.OrderItems.Select(i => i.ToDto()).ToList()
    };

    public static DTOs.Category ToDto(this Models.Category category) => new()
    {
        Id = category.Id,
        Name = category.Name
    };

    public static DTOs.Product ToDto(this Models.Product product) => new()
    {
        Id = product.Id,
        Name = product.Name,
        Price = product.Price,
        Description = product.Description,
        Category = product.Category.ToDto(),
        ImagePath = product.ImagePath,
        StockQuantity = product.StockQuantity,
        ItemsPerPackage = product.ItemsPerPackage,
        IsAvailable = product.IsAvailable,
        AverageRating = product.AverageRating,
        RatingsCount = product.RatingsCount,
        Reviews = product.Reviews.Select(r => r.ToDto()).ToList()
    };

    public static DTOs.Review ToDto(this Models.Review review) => new()
    {
        Id = review.Id,
        User = review.User.ToDto(),
        Rating = review.Rating,
        Comment = review.Comment,
        CreatedAt = review.CreatedAt
    };

    public static DTOs.User ToDto(this Models.User user) => new()
    {
        Id = user.Id,
        Login = user.Login,
        Role = user.Role.Name,
        CreatedAt = user.CreatedAt
    };
}
