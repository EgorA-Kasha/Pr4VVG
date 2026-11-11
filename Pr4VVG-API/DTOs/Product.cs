namespace Pr4VVG_API.DTOs;

public struct Category
{
    public int Id;
    public string Name;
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
    public int ItemsPerPackage;
    public bool IsAvailable;
    public double AverageRating;
    public int RatingsCount;
    public IList<Review> Reviews;
}
