using Microsoft.EntityFrameworkCore;
using Pr4VVG_API.DTOs.Requests;
using Pr4VVG_API.Models;

namespace Pr4VVG_API.Services
{
    public class ProductsService
    {
        private readonly MarketplaceContext _context;
        public ProductsService(MarketplaceContext context)
        {
            _context = context;
        }
        public async Task<List<Product>> GetAllAsync()
        {
            return await _context.Products.ToListAsync();
        }
        public async Task<List<Category>> GetAllCategoryAsync()
        {
            return await _context.Categories.ToListAsync(); 
        }
        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _context.Products.FindAsync(id);
        }
        public async Task<List<Product>> GetAllForUserAsync()
        {
            return await _context.Products.Where(a => a.IsAvailable).ToListAsync();
        }
        public async Task<Product> CreateAsync(CreateProductReques request)
        {
            var product = new Product
            {
                Name = request.Name,
                Price = request.Price,
                Description = request.Description,
                ImagePath= request.ImagePath,
                ItemsPerPackage= request.ItemsPerPackage,
                StockQuantity= request.StockQuantity,
                CategoryId= request.CategoryId,
                IsAvailable = request.isAvailable,  
                AverageRating=0,
                RatingsCount=0,
            };
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return product;
        }
        public async Task<Product?> EditAsync(int id, CreateProductReques request)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return null;
            }
            product.Name = request.Name;
            product.Price = request.Price;
            product.Description = request.Description;
            product.CategoryId = request.CategoryId;
            product.ImagePath = request.ImagePath;
            product.StockQuantity = request.StockQuantity;
            product.ItemsPerPackage = request.ItemsPerPackage;
            product.IsAvailable = request.isAvailable;
            await _context.SaveChangesAsync();
            return product;
        }
    }
}
