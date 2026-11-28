using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Pr4.Common.DTOs
{

    public struct Category
    {
        public int Id{ get; set; }
        public string Name { get; set; }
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
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price{ get; set; }
        public string? Description { get; set; }
        public Category Category { get; set; }
        public string ImagePath { get; set; }
        public int StockQuantity { get; set; }
        public int? ItemsPerPackage { get; set; }
        public bool IsAvailable { get; set; }
        public double AverageRating { get; set; }
        public int RatingsCount { get; set; }
        public IList<Review> Reviews { get; set; }
        public string FullImagePath => string.IsNullOrWhiteSpace(ImagePath)
       ? "/Resources/placeholder.png"
       : $"/Resources/{ImagePath}";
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