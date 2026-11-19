namespace Pr4VVG_API.DTOs.Requests
{
    public class CreateProductReques
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public int CategoryId { get; set; }
        public string ImagePath { get; set; }
        public int StockQuantity { get; set; }
        public int? ItemsPerPackage { get; set; }
        public bool isAvailable { get; internal set; }
    }
}
