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
            var List = await _context.CartItems.Where(a => a.UserId == userId).ToListAsync();
            List<CreateCartItemReques> a=new List<CreateCartItemReques>();
            foreach ( CartItem i in List )
            {
                a.Add( new CreateCartItemReques() { Id = i.Id,UserId = i.UserId,Product=i.Product,Quantity=i.Quantity});
            }
            return a;
        }
        public async Task<bool> DeleteCartItemAsync(int CartItemId)
        {
            var item = await _context.CartItems.FirstAsync(a => a.Id == CartItemId);
            if(item != null)
            {
                _context.CartItems.Remove(item);
                await _context.SaveChangesAsync();
                return true;
            }
            {
                return false;
            }            
        }
        public async Task<bool> MinusCartItemAsync(int CartItemId)
        {
            var item = await _context.CartItems.FirstAsync(a => a.Id == CartItemId);
            if (item != null)
            {
                if (item.Quantity == 1)
                {
                    item.Quantity -= 1;
                    await _context.SaveChangesAsync();
                    return true;
                }
                else
                {
                    _context.CartItems.Remove(item);
                    await _context.SaveChangesAsync();
                    return true;
                }
            }
            {
                return false;
            }
        }
        public async Task<CartItem> AddCartItemAsync(int UserId,int ProductId)
        {
            var item = await _context.CartItems.FirstOrDefaultAsync(a =>a.UserId==UserId && a.ProductId == ProductId);
            if(item != null)
            {
                item.Quantity += 1;
                await _context.SaveChangesAsync();
                return item;
            }
            else
            {
                item = new CartItem { UserId = UserId, ProductId = ProductId, Quantity = 1 };
                await _context.CartItems.AddAsync(item);
                await _context.SaveChangesAsync();
                return item;
            }
        }
    }
}
