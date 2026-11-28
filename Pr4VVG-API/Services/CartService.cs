using EntityFramework.Exceptions.Common;
using Microsoft.EntityFrameworkCore;
using Pr4VVG_API.Mappings;
using DTOs = Pr4.Common.DTOs;

namespace Pr4VVG_API.Services
{
    public enum CartUpdateResult
    {
        Success,
        UserNotFound,
        ProductNotFound
    }

    public class CartService
    {
        private readonly Models.MarketplaceContext _context;

        public CartService(Models.MarketplaceContext context) => _context = context;

        public async Task<List<DTOs.CartLine>> GetCartByUserIdAsync(int userId)
        {
            return await _context.CartItems
                .AsNoTracking()
                .Where(a => a.UserId == userId)
                .Include(a => a.Product)
                    .ThenInclude(p => p.Category)
                .Include(a => a.Product)
                    .ThenInclude(p => p.Reviews)
                        .ThenInclude(r => r.User)
                            .ThenInclude(u => u.Role)
                .Select(i => new DTOs.CartLine
                {
                    Count = i.Quantity,
                    Product = i.Product.ToDto()
                })
                .ToListAsync();
        }

        public async Task<CartUpdateResult> SetCartProductQuantityAsync(int userId, int productId, int quantity)
        {
            var item = await _context.CartItems
                .FirstOrDefaultAsync(a => a.UserId == userId && a.ProductId == productId);

            if (quantity <= 0)
            {
                if (item is not null)
                {
                    _context.CartItems.Remove(item);
                    await _context.SaveChangesAsync();
                }
                else if (!await _context.Users.AnyAsync(u => u.Id == userId))
                {
                    return CartUpdateResult.UserNotFound;
                }

                return CartUpdateResult.Success;
            }

            if (item is null)
            {
                item = new Models.CartItem { UserId = userId, ProductId = productId, Quantity = quantity };
                _context.CartItems.Add(item);
            }
            else
            {
                item.Quantity = quantity;
            }

            try
            {
                await _context.SaveChangesAsync();
                return CartUpdateResult.Success;
            }
            catch (ReferenceConstraintException ex)
            {
                if (ex.ConstraintName == "FK_Cart_User" ||
                    !await _context.Users.AnyAsync(u => u.Id == userId))
                    return CartUpdateResult.UserNotFound;

                return CartUpdateResult.ProductNotFound;
            }
        }
    }
}
