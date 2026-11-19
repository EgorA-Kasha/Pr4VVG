using Microsoft.EntityFrameworkCore;

namespace Pr4VVG_API.Services
{
    public class FavoriteService
    {
        private readonly Models.MarketplaceContext _context;

        public async Task<List<DTOs.Product>> GetFavoritesByUserIdAsync(int userId)
        {
            return await _context.Favorites
                .AsNoTracking()
                .Where(a => a.UserId == userId)
                .Include(a => a.Product)
                .Select(a => new DTOs.Product(a.Product))
                .ToListAsync();
        }

        public async Task<bool> AddToFavoritesAsync(int userId, int productId)
        {
            try
            {
                if (await _context.Favorites.AnyAsync(a => a.UserId == userId && a.ProductId == productId))
                    return true;
                _context.Favorites.Add(new Models.Favorite { UserId = userId, ProductId = productId });
                /* Почему не AddAsync?
                AddAsync: "This method is async only to allow special value generators, such as the one used by
                    'Microsoft.EntityFrameworkCore.Metadata.SqlServerValueGenerationStrategy.SequenceHiLo', to
                    access the database asynchronously. For all other cases the non async method
                    should be used." (орфография сохранена)
                */
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> RemoveFromFavoritesAsync(int userId, int productId)
        {
            try
            {
                var record = await _context.Favorites.Where(a => a.UserId == userId && a.ProductId == productId)
                    .FirstOrDefaultAsync();
                if (record == null)
                    return true;
                _context.Favorites.Remove(record);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                // Если записи нет, то считать удаление успешным
                return !await _context.Favorites.AnyAsync(a => a.UserId == userId && a.ProductId == productId);
            }
        }
    }
}
