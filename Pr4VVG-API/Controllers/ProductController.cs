using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pr4VVG_API.DTOs.Requests;
using Pr4VVG_API.Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Pr4VVG_API.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ProductsService _service;
        public ProductController(ProductsService service)
        {
            _service = service;
        }
        [HttpGet("me")]
        [Authorize]
        public IActionResult GetMe()
        {
            string? login = User.Identity?.Name;
            string? role = User.FindFirst("role")?.Value;
            return Ok(new
            {
                login,
                role
            });
        }
        [HttpGet("productsA")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll()
        {
            var products = await _service.GetAllAsync();

            return Ok(products);
        }
        [HttpGet("categories")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllCategory()
        {
            var categories = await _service.GetAllCategoryAsync();
            return Ok(categories);
        }
        [HttpGet("products")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllForUser()
        {
            var products = await _service.GetAllForUserAsync();
            return Ok(products);
        }
        [HttpGet("products/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetById(int Id)
        {
            var product = await _service.GetByIdAsync(Id);
            return Ok(product);
        }
        [HttpPost("addproduct")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateProduct(CreateProductReques request)
        {
            var product = await _service.CreateAsync(request);
            return Ok(product);
        }
        [HttpPut("editproduct")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> EditProduct(int id, CreateProductReques request)
        {
            var product = await _service.EditAsync(id,request);
            return Ok(product);
        }
    }
}
