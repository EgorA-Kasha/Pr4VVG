using System.Collections.Generic;

namespace Pr4.Common.DTOs
{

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

    public struct ProductPatch
    {
        [NotNullIfSpecified]
        public Optional<string> Name;
        public Optional<decimal> Price;
        public Optional<string?> Description;
        public Optional<int> Category;
        [NotNullIfSpecified]
        public Optional<string> ImagePath;
        public Optional<int> StockQuantity;
        public Optional<int?> ItemsPerPackage;
        public Optional<bool> IsAvailable;
    }
}