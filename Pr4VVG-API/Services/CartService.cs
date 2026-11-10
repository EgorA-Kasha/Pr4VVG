using Microsoft.EntityFrameworkCore;
using Pr4VVG_API.DTOs.Requests;
using Pr4VVG_API.Models;

namespace Pr4VVG_API.Services
{
    public class CartService
    {
        private readonly MarketplaceContext _context;
        public async Task<List<CreateCartItemReques>> GetAllByUserIdAsync(int userId)
        {
            return await _context.CartItems
                .AsNoTracking()
                .Where(a => a.UserId == userId)
                .Include(a => a.Product)
                .Select(i => new CreateCartItemReques
                {
                    Id = i.Id,
                    UserId = i.UserId,
                    Quantity = i.Quantity,
                    Product = i.Product
                })
                .ToListAsync();
        }
        public async Task<bool> DeleteCartItemAsync(int cartItemId)
        {
            var item = await _context.CartItems
                .FirstOrDefaultAsync(a => a.Id == cartItemId);

            if (item is null) return false;

            _context.CartItems.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> MinusCartItemAsync(int cartItemId)
        {
            var item = await _context.CartItems
                .FirstOrDefaultAsync(a => a.Id == cartItemId);

            if (item is null) return false;

            if (item.Quantity <= 1)
            {
                _context.CartItems.Remove(item); 
            }
            else
            {
                item.Quantity -= 1;
            }
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<CartItem?> AddCartItemAsync(int userId, int productId)
        {
            var productExists = await _context.Products.AnyAsync(p => p.Id == productId);
            if (!productExists) return null;
            var item = await _context.CartItems
                .FirstOrDefaultAsync(a => a.UserId == userId && a.ProductId == productId);
            if (item is not null)
            {
                item.Quantity += 1;
            }
            else
            {
                item = new CartItem { UserId = userId, ProductId = productId, Quantity = 1 };
                await _context.CartItems.AddAsync(item);
            }
            await _context.SaveChangesAsync();
            return item;
        }
    }
}
