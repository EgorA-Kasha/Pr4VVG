using Microsoft.EntityFrameworkCore;
using Pr4VVG_API.Models;
using Pr4VVG_API.Mappings;
using DTOs = Pr4.Common.DTOs;

namespace Pr4VVG_API.Services;

public class OrderService
{
    private readonly MarketplaceContext _context;

    public OrderService(MarketplaceContext context) => _context = context;

    private IQueryable<Order> QueryWithDetails() =>
        _context.Orders
            .AsNoTracking()
            .Include(o => o.User)
                .ThenInclude(u => u.Role)
            .Include(o => o.DeliveryMethod)
            .Include(o => o.PickupPoint)
            .Include(o => o.Status)
            .Include(o => o.OrderItems)
                .ThenInclude(i => i.Product)
                    .ThenInclude(p => p.Category)
            .Include(o => o.OrderItems)
                .ThenInclude(i => i.Product)
                    .ThenInclude(p => p.Reviews)
                        .ThenInclude(r => r.User)
                            .ThenInclude(u => u.Role);

    public async Task<List<DTOs.Order>> GetOrdersAsync(int? userId)
    {
        var query = QueryWithDetails();
        if (userId.HasValue)
            query = query.Where(o => o.UserId == userId.Value);

        return await query.Select(o => o.ToDto()).ToListAsync();
    }

    public async Task<DTOs.Order?> GetByIdAsync(int id)
    {
        var order = await QueryWithDetails().FirstOrDefaultAsync(o => o.Id == id);
        return order == null ? null : order.ToDto();
    }

    public async Task<(DTOs.Order? Order, string? Error)> CreateAsync(int userId, DTOs.OrderNew request)
    {
        var hasProducts = request.Products is { Count: > 0 };
        if (request.FromCart && hasProducts)
            return (null, "При создании заказа из корзины список Products должен быть пустым");
        if (!request.FromCart && !hasProducts)
            return (null, "Список товаров не может быть пустым");

        if (string.IsNullOrWhiteSpace(request.DeliveryMethod))
            return (null, "Указанный способ доставки не существует");

        var deliveryMethod = await _context.DeliveryMethods
            .FirstOrDefaultAsync(d => d.Name == request.DeliveryMethod);
        if (deliveryMethod == null)
            return (null, "Указанный способ доставки не существует");

        var hasAddress = !string.IsNullOrWhiteSpace(request.DeliveryAddress);
        var hasPickupPoint = request.PickupPoint.HasValue;
        if (hasAddress == hasPickupPoint)
            return (null, "Необходимо указать либо адрес доставки, либо пункт выдачи");

        var methodNameLower = deliveryMethod.Name.ToLowerInvariant();
        if ((methodNameLower.Contains("самовывоз") || methodNameLower.Contains("pickup")) && !hasPickupPoint)
            return (null, "Для самовывоза необходимо указать пункт выдачи");
        if ((methodNameLower.Contains("курьер") || methodNameLower.Contains("доставка") ||
             methodNameLower.Contains("courier") || methodNameLower.Contains("delivery")) && !hasAddress)
            return (null, "Для доставки необходимо указать адрес доставки");

        if (hasPickupPoint)
        {
            var pickupPoint = await _context.PickupPoints.FirstOrDefaultAsync(p => p.Id == request.PickupPoint!.Value);
            if (pickupPoint == null || !pickupPoint.IsActive)
                return (null, "Указанный пункт выдачи не найден или неактивен");
        }

        List<(int ProductId, int Count)> requestedLines;
        List<CartItem>? cartItemsToRemove = null;

        if (request.FromCart)
        {
            cartItemsToRemove = await _context.CartItems
                .Where(c => c.UserId == userId)
                .ToListAsync();
            if (cartItemsToRemove.Count == 0)
                return (null, "Корзина пуста");

            requestedLines = cartItemsToRemove
                .Select(c => (c.ProductId, c.Quantity))
                .ToList();
        }
        else
        {
            requestedLines = request.Products
                .Select(p => (p.Product.Id, p.Count))
                .ToList();
        }

        if (requestedLines.Any(l => l.Count <= 0))
            return (null, "Количество каждого товара должно быть больше 0");

        var groupedLines = requestedLines
            .GroupBy(l => l.ProductId)
            .Select(g => (ProductId: g.Key, Count: g.Sum(x => x.Count)))
            .ToList();

        var productIds = groupedLines.Select(l => l.ProductId).ToList();
        var products = await _context.Products
            .Where(p => productIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id);

        var orderItems = new List<OrderItem>(groupedLines.Count);
        decimal totalPrice = 0;

        foreach (var (productId, count) in groupedLines)
        {
            if (!products.TryGetValue(productId, out var product) || !product.IsAvailable)
                return (null, $"Товар с id={productId} не найден или недоступен");

            if (product.StockQuantity < count)
                return (null, $"Недостаточно товара '{product.Name}' на складе");

            product.StockQuantity -= count;
            totalPrice += product.Price * count;
            orderItems.Add(new OrderItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Quantity = count,
                UnitPrice = product.Price
            });
        }

        var order = new Order
        {
            UserId = userId,
            TotalPrice = (double)totalPrice,
            DeliveryMethodId = deliveryMethod.Id,
            DeliveryAddress = hasAddress ? request.DeliveryAddress : null,
            PickupPointId = request.PickupPoint,
            StatusId = 1,
            OrderItems = orderItems
        };

        _context.Orders.Add(order);
        if (cartItemsToRemove != null)
            _context.CartItems.RemoveRange(cartItemsToRemove);

        await _context.SaveChangesAsync();

        var created = await QueryWithDetails().FirstAsync(o => o.Id == order.Id);
        return (created.ToDto(), null);
    }

    public async Task<(DTOs.Order? Order, bool NotFound, string? BadRequestError)> PatchAsync(int id, DTOs.OrderPatch patch)
    {
        var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == id);
        if (order == null)
            return (null, true, null);

        if (patch.Status.IsSpecified)
        {
            var status = await _context.OrderStatuses.FirstOrDefaultAsync(s => s.Name == patch.Status.Value);
            if (status == null)
                return (null, false, "Указанный статус заказа не существует");

            order.StatusId = status.Id;
            await _context.SaveChangesAsync();
        }

        var updated = await QueryWithDetails().FirstAsync(o => o.Id == id);
        return (updated.ToDto(), false, null);
    }
}
