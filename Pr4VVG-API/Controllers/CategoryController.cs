using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pr4VVG_API.Services;
using DTOs = Pr4.Common.DTOs;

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
        if (string.IsNullOrWhiteSpace(categoryNew.Name))
            return BadRequest("Название категории не может быть пустым");

        var (category, error) = await _service.CreateCategory(categoryNew.Name);
        return error switch
        {
            CategoryMutationError.None => Ok(category!.Value),
            CategoryMutationError.DuplicateName => BadRequest("Категория с таким названием уже существует"),
            _ => throw new InvalidOperationException()
        };
    }

    [HttpPatch]
    [Authorize(Roles = "Admin")]
    [Route("{categoryId:int}")]
    public async Task<IActionResult> RenameCategory([FromRoute] int categoryId, DTOs.CategoryPatch categoryPatch)
    {
        if (string.IsNullOrWhiteSpace(categoryPatch.Name))
            return BadRequest("Название категории не может быть пустым");

        var (category, error) = await _service.RenameCategory(categoryId, categoryPatch.Name);
        return error switch
        {
            CategoryMutationError.None => Ok(category!.Value),
            CategoryMutationError.NotFound => NotFound("Указанной категории не существует"),
            CategoryMutationError.DuplicateName => BadRequest("Категория с таким названием уже существует"),
            _ => throw new InvalidOperationException()
        };
    }
}
