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
        public async Task<List<Order>> GetAllAsync(int Userid)
        {
            return await _context.Orders.Where(a=>a.UserId==Userid).ToListAsync();
        }
        /*public async Task<List<Product>> GetAllProducts(int Userid)
        {
            List<Product> products = new List<Product>();
            var orders = _context.orders
            return await _context.Orders.Where(a => a.UserId == Userid).ToListAsync();
        }*/
    }
}
