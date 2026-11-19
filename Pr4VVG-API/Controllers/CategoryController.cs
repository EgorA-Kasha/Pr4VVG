using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pr4VVG_API.Services;

namespace Pr4VVG_API.Controllers;

[ApiController]
[Route("api/category")]
public class CategoryController : ControllerBase
{
    private readonly CategoryService _service;

    public CategoryController(CategoryService service)
    {
        _service = service;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> ListCategories()
    {
        var categories = await _service.GetCategories();
        return Ok(categories);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateCategory(DTOs.CategoryNew categoryNew)
    {
        var category = await _service.CreateCategory(categoryNew.Name);
        return Ok(category);
    }

    [HttpPatch]
    [Authorize(Roles = "Admin")]
    [Route("{categoryId:int}")]
    public async Task<IActionResult> RenameCategory([FromRoute] int categoryId, DTOs.CategoryPatch categoryPatch)
    {
        var ok = await _service.RenameCategory(categoryId, categoryPatch.Name);
        return ok
            ? NoContent()
            : NotFound("Указанной категории не существует");
    }
}
