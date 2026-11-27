using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pr4VVG_API.Services;
using DTOs = Pr4.Common.DTOs;

namespace Pr4VVG_API.Controllers;

[Route("api/product")]
[ApiController]
public class ProductController : ControllerBase
{
    private readonly ProductsService _service;

    public ProductController(ProductsService service) => _service = service;

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll(
        [FromQuery(Name = "name_contains")] string? nameContains,
        [FromQuery(Name = "price_ge")] decimal? priceGe,
        [FromQuery(Name = "price_le")] decimal? priceLe,
        [FromQuery(Name = "category")] int? category,
        [FromQuery(Name = "all")] bool? all)
    {
        if (all == true)
        {
            if (!this.TryGetUserId(out _))
                return Unauthorized(new { message = "Этот метод доступен только авторизованным пользователям" });

            if (!User.IsAdmin())
                return StatusCode(StatusCodes.Status403Forbidden,
                    new { message = "Просмотр скрытых товаров доступен только администраторам" });
        }

        var products = await _service.GetProductsAsync(nameContains, priceGe, priceLe, category, all == true);
        return Ok(products);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        var product = await _service.GetByIdAsync(id, User.IsAdmin());
        return product.HasValue
            ? Ok(product.Value)
            : NotFound("Указанного товара не существует");
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateProduct(DTOs.ProductNew request)
    {
        var (product, error) = await _service.CreateAsync(request);
        return error switch
        {
            ProductMutationError.None => CreatedAtAction(nameof(GetById), new { id = product!.Value.Id }, product.Value),
            ProductMutationError.CategoryNotFound => BadRequest("Указанной категории не существует"),
            _ => throw new InvalidOperationException()
        };
    }

    [HttpPatch("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> PatchProduct([FromRoute] int id, DTOs.ProductPatch request)
    {
        var (product, error) = await _service.PatchAsync(id, request);
        return error switch
        {
            ProductMutationError.None => Ok(product!.Value),
            ProductMutationError.ProductNotFound => NotFound("Указанного товара не существует"),
            ProductMutationError.CategoryNotFound => BadRequest("Указанной категории не существует"),
            _ => throw new InvalidOperationException()
        };
    }
}
