using Pr4VVG_API.Models;

namespace Pr4VVG_API.DTOs.Requests
{
    public class CreateCartItemReques
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public int Quantity { get; set; }

        public Product? Product { get; set; }
    }
}
