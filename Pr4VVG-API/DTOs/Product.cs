namespace Pr4VVG_API.DTOs;

public struct Category(Models.Category category)
{
    public int Id = category.Id;
    public string Name = category.Name;
}

public struct CategoryNew
{
    public string Name;
}

public struct CategoryPatch
{
    public string Name; // fixme спецификации: отличается от OrderPatch
}

public struct Product(Models.Product product)
{
    public int Id = product.Id;
    public string Name = product.Name;
    public decimal Price = product.Price;
    public string? Description = product.Description;
    public Category Category = new(product.Category);
    public string ImagePath = product.ImagePath;
    public int StockQuantity = product.StockQuantity;
    public int? ItemsPerPackage = product.ItemsPerPackage;
    public bool IsAvailable = product.IsAvailable;
    public double AverageRating = product.AverageRating;
    public int RatingsCount = product.RatingsCount;
    public IList<Review> Reviews = product.Reviews.Select(r => new Review(r)).ToList();
}

public struct ProductNew
{
    public string Name;
    public decimal Price;
    public string? Description;
    public int Category;
    public string ImagePath;
    public int? ItemsPerPackage;
}

// todo ProductPatch
