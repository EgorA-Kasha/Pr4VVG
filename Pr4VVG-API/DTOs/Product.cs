namespace Pr4VVG_API.DTOs;

public struct Category
{
    public int Id;
    public string Name;
}

public struct CategoryNew
{
    public string Name;
}

public struct CategoryPatch
{
    public string Name; // fixme спецификации: отличается от OrderPatch
}

public struct Product
{
    public int Id;
    public string Name;
    public decimal Price;
    public string? Description;
    public Category Category;
    public string ImagePath;
    public int StockQuantity;
    public int? ItemsPerPackage;
    public bool IsAvailable;
    public double AverageRating;
    public int RatingsCount;
    public IList<Review> Reviews;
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
