using Microsoft.EntityFrameworkCore;
using Pr4VVG_API.Models;

namespace Pr4VVG_API.Services
{
    public class CartService
    {
        private readonly MarketplaceContext _context;
        public async Task<List<CartItem>> GetAllByUserIdAsync(int userId)
        {
            return await _context.CartItems.Where(a => a.UserId == userId).ToListAsync();
        }
    }
}
