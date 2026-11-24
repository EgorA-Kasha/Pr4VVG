using Microsoft.EntityFrameworkCore;

namespace Pr4VVG_API.Services
{
    public class CategoryService
    {
        private readonly Models.MarketplaceContext _context;

        public CategoryService(Models.MarketplaceContext context) => _context = context;

        public async Task<List<DTOs.Category>> GetCategories()
        {
            return await _context.Categories
                .AsNoTracking()
                .Select(x => new DTOs.Category(x))
                .ToListAsync();
        }

        public async Task<DTOs.Category> CreateCategory(string categoryName)
        {
            var category = new Models.Category { Name = categoryName };
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return new DTOs.Category(category);
        }

        public async Task<bool> RenameCategory(int categoryId, string newName)
        {
            var category = await _context.Categories.Where(x => x.Id == categoryId).FirstOrDefaultAsync();
            if (category == null)
                return false;
            category.Name = newName;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
