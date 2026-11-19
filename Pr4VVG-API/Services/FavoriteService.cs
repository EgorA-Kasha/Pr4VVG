using Microsoft.EntityFrameworkCore;
using Pr4VVG_API.Models;

namespace Pr4VVG_API.Services
{
    public class FavoriteService
    {
        private readonly MarketplaceContext _context;
        public FavoriteService(MarketplaceContext context)
        {
            _context = context;
        }
        public async Task<List<Favorite>> GetAllByUserIdAsync(int userId)
        {
            return await _context.Favorites.Where(a => a.UserId == userId).ToListAsync();
        }
    }
}
