using EntityFramework.Exceptions.Common;
using Microsoft.EntityFrameworkCore;
using Pr4VVG_API.Mappings;
using DTOs = Pr4.Common.DTOs;

namespace Pr4VVG_API.Services
{
    public enum CategoryMutationError
    {
        None,
        NotFound,
        DuplicateName
    }

    public class CategoryService
    {
        private readonly Models.MarketplaceContext _context;

        public CategoryService(Models.MarketplaceContext context) => _context = context;

        public async Task<List<DTOs.Category>> GetCategories()
        {
            return await _context.Categories
                .AsNoTracking()
                .Select(x => x.ToDto())
                .ToListAsync();
        }

        public async Task<(DTOs.Category? Category, CategoryMutationError Error)> CreateCategory(string categoryName)
        {
            var category = new Models.Category { Name = categoryName };
            _context.Categories.Add(category);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (UniqueConstraintException)
            {
                return (null, CategoryMutationError.DuplicateName);
            }

            return (category.ToDto(), CategoryMutationError.None);
        }

        public async Task<(DTOs.Category? Category, CategoryMutationError Error)> RenameCategory(int categoryId, string newName)
        {
            var category = await _context.Categories.Where(x => x.Id == categoryId).FirstOrDefaultAsync();
            if (category == null)
                return (null, CategoryMutationError.NotFound);

            category.Name = newName;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (UniqueConstraintException)
            {
                return (null, CategoryMutationError.DuplicateName);
            }

            return (category.ToDto(), CategoryMutationError.None);
        }
    }
}
