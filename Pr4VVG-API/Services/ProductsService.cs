using EntityFramework.Exceptions.Common;
using Microsoft.EntityFrameworkCore;
using Pr4VVG_API.Models;
using Pr4VVG_API.Mappings;
using DTOs = Pr4.Common.DTOs;

namespace Pr4VVG_API.Services;

public enum ProductMutationError
{
    None,
    ProductNotFound,
    CategoryNotFound
}

public class ProductsService
{
    private readonly MarketplaceContext _context;

    public ProductsService(MarketplaceContext context) => _context = context;

    private IQueryable<Product> QueryWithDetails() =>
        _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Reviews)
                .ThenInclude(r => r.User)
                    .ThenInclude(u => u.Role);

    public async Task<List<DTOs.Product>> GetProductsAsync(
        string? nameContains,
        decimal? priceGe,
        decimal? priceLe,
        int? categoryId,
        bool includeUnavailable)
    {
        var query = QueryWithDetails();

        if (!includeUnavailable)
            query = query.Where(p => p.IsAvailable);
        if (!string.IsNullOrEmpty(nameContains))
            query = query.Where(p => p.Name.Contains(nameContains));
        if (priceGe.HasValue)
            query = query.Where(p => p.Price >= priceGe.Value);
        if (priceLe.HasValue)
            query = query.Where(p => p.Price <= priceLe.Value);
        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId.Value);

        return await query.Select(p => p.ToDto()).ToListAsync();
    }

    public async Task<DTOs.Product?> GetByIdAsync(int id, bool includeUnavailable)
    {
        var query = QueryWithDetails().Where(p => p.Id == id);
        if (!includeUnavailable)
            query = query.Where(p => p.IsAvailable);

        var product = await query.FirstOrDefaultAsync();
        return product == null ? null : product.ToDto();
    }

    public async Task<(DTOs.Product? Product, ProductMutationError Error)> CreateAsync(DTOs.ProductNew request)
    {
        var product = new Product
        {
            Name = request.Name,
            Price = request.Price,
            Description = request.Description,
            CategoryId = request.Category,
            ImagePath = request.ImagePath,
            ItemsPerPackage = request.ItemsPerPackage,
            StockQuantity = 0,
            IsAvailable = true,
            AverageRating = 0,
            RatingsCount = 0
        };

        _context.Products.Add(product);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (ReferenceConstraintException)
        {
            return (null, ProductMutationError.CategoryNotFound);
        }

        var created = await QueryWithDetails().FirstAsync(p => p.Id == product.Id);
        return (created.ToDto(), ProductMutationError.None);
    }

    public async Task<(DTOs.Product? Product, ProductMutationError Error)> PatchAsync(int id, DTOs.ProductPatch patch)
    {
        var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
        if (product == null)
            return (null, ProductMutationError.ProductNotFound);

        if (patch.Name.IsSpecified)
            product.Name = patch.Name.Value;
        if (patch.Price.IsSpecified)
            product.Price = patch.Price.Value;
        if (patch.Description.IsSpecified)
            product.Description = patch.Description.Value;
        if (patch.Category.IsSpecified)
            product.CategoryId = patch.Category.Value;
        if (patch.ImagePath.IsSpecified)
            product.ImagePath = patch.ImagePath.Value;
        if (patch.StockQuantity.IsSpecified)
            product.StockQuantity = patch.StockQuantity.Value;
        if (patch.ItemsPerPackage.IsSpecified)
            product.ItemsPerPackage = patch.ItemsPerPackage.Value;
        if (patch.IsAvailable.IsSpecified)
            product.IsAvailable = patch.IsAvailable.Value;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (ReferenceConstraintException)
        {
            return (null, ProductMutationError.CategoryNotFound);
        }

        var updated = await QueryWithDetails().FirstAsync(p => p.Id == product.Id);
        return (updated.ToDto(), ProductMutationError.None);
    }
}
