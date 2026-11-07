using Microsoft.EntityFrameworkCore;
using Pr4VVG_API.Models;

namespace Pr4VVG_API.Services
{
    public class OrderService
    {
        private readonly MarketplaceContext _context;
        public OrderService(MarketplaceContext context)
        {
            _context = context;
        }
        public async Task<List<Order>> GetAllAsync()
        {
            return await _context.Orders.ToListAsync();
        }
        public async Task<List<Order>> GetAllByUserIdAsync(int userId)
        {
            return await _context.Orders.Where(a=>a.UserId==userId).ToListAsync();
        }
        public async Task<List<PickupPoint>> GetAllPointAsync()
        {
            return await _context.PickupPoints.ToListAsync();
        }
        public async Task<List<OrderStatus>> GetAllStatusAsync()
        {
            return await _context.OrderStatuses.ToListAsync();
        }
        public async Task<List<DeliveryMethod>> GetAllMethodsAsync()
        {
            return await _context.DeliveryMethods.ToListAsync();
        }
    }
}
