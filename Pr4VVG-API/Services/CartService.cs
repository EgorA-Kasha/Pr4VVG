using Microsoft.EntityFrameworkCore;
using Product = Pr4VVG_API.DTOs.Product;

namespace Pr4VVG_API.Services
{
    public class CartService
    {
        private readonly Models.MarketplaceContext _context;
        public async Task<List<DTOs.CartLine>> GetCartByUserIdAsync(int userId)
        {
            return await _context.CartItems
                .AsNoTracking()
                .Where(a => a.UserId == userId)
                .Include(a => a.Product)
                .Select(i => new DTOs.CartLine
                {
                    Count = i.Quantity,
                    Product = new Product(i.Product)
                })
                .ToListAsync();
        }

        public async Task<bool> SetCartProductQuantityAsync(int userId, int productId, int quantity)
        {
            var item = await _context.CartItems
                .FirstOrDefaultAsync(a => a.UserId == userId && a.ProductId == productId);

            if (quantity <= 1)
            {
                if (item is not null)
                    _context.CartItems.Remove(item);
            }
            else
            {
                if (item is null)
                {
                    var productExists = await _context.Products.AnyAsync(p => p.Id == productId);
                    if (!productExists)
                        return false;
                    item = new Models.CartItem { UserId = userId, ProductId = productId, Quantity = quantity };
                    await _context.CartItems.AddAsync(item);
                }
                else
                {
                    item.Quantity = quantity;
                }
            }
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
