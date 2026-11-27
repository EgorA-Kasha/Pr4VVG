using EntityFramework.Exceptions.Common;
using Microsoft.EntityFrameworkCore;
using Pr4VVG_API.Mappings;
using DTOs = Pr4.Common.DTOs;

namespace Pr4VVG_API.Services
{
    public enum FavoriteAddResult
    {
        Success,
        UserNotFound,
        ProductNotFound
    }

    public class FavoriteService
    {
        private readonly Models.MarketplaceContext _context;

        public FavoriteService(Models.MarketplaceContext context) => _context = context;

        public async Task<List<DTOs.Product>> GetFavoritesByUserIdAsync(int userId)
        {
            return await _context.Favorites
                .AsNoTracking()
                .Where(a => a.UserId == userId)
                .Include(a => a.Product)
                    .ThenInclude(p => p.Category)
                .Include(a => a.Product)
                    .ThenInclude(p => p.Reviews)
                        .ThenInclude(r => r.User)
                            .ThenInclude(u => u.Role)
                .Select(a => a.Product.ToDto())
                .ToListAsync();
        }

        public async Task<FavoriteAddResult> AddToFavoritesAsync(int userId, int productId)
        {
            if (userId <= 0)
                return FavoriteAddResult.UserNotFound;
            if (productId <= 0)
                return FavoriteAddResult.ProductNotFound;

            if (await _context.Favorites.AnyAsync(a => a.UserId == userId && a.ProductId == productId))
                return FavoriteAddResult.Success;

            _context.Favorites.Add(new Models.Favorite { UserId = userId, ProductId = productId });
            /* Почему не AddAsync?
            AddAsync: "This method is async only to allow special value generators, such as the one used by
                'Microsoft.EntityFrameworkCore.Metadata.SqlServerValueGenerationStrategy.SequenceHiLo', to
                access the database asynchronously. For all other cases the non async method
                should be used." (орфография сохранена)
            */
            try
            {
                await _context.SaveChangesAsync();
                return FavoriteAddResult.Success;
            }
            catch (ReferenceConstraintException ex)
            {
                if (ex.ConstraintName == "FK_Favorites_User" ||
                    !await _context.Users.AnyAsync(u => u.Id == userId))
                    return FavoriteAddResult.UserNotFound;

                return FavoriteAddResult.ProductNotFound;
            }
            catch (UniqueConstraintException)
            {
                // Запись была добавлена конкурентно
                return FavoriteAddResult.Success;
            }
        }

        public async Task<bool> RemoveFromFavoritesAsync(int userId, int productId)
        {
            var record = await _context.Favorites
                .FirstOrDefaultAsync(a => a.UserId == userId && a.ProductId == productId);
            if (record == null)
                return await _context.Users.AnyAsync(u => u.Id == userId);

            _context.Favorites.Remove(record);
            try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                // Если записи нет, то считать удаление успешным
                return !await _context.Favorites.AnyAsync(a => a.UserId == userId && a.ProductId == productId);
            }
        }
    }
}
