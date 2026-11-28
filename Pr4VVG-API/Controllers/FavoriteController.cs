using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pr4VVG_API.Services;
using DTOs = Pr4.Common.DTOs;

namespace Pr4VVG_API.Controllers;

[ApiController]
[Route("api/user/{userId:int}/favorite")]
[Authorize]
public class FavoriteController : ControllerBase
{
    private readonly FavoriteService _service;

    public FavoriteController(FavoriteService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetMyFavorites([FromRoute] int userId)
    {
        var authorizationError = this.AuthorizeUserOrAdmin(userId);
        if (authorizationError != null)
            return authorizationError;
        var myFavorites = await _service.GetFavoritesByUserIdAsync(userId);
        return Ok(myFavorites);
    }

    [HttpDelete("{productId:int}")]
    public async Task<IActionResult> Delete([FromRoute] int userId, [FromRoute] int productId)
    {
        var authorizationError = this.AuthorizeUserOrAdmin(userId);
        if (authorizationError != null)
            return authorizationError;
        var ok = await _service.RemoveFromFavoritesAsync(userId, productId);
        return ok
            ? NoContent()
            : NotFound("Указанного пользователя не существует");
    }

    [HttpPost]
    public async Task<IActionResult> AddToFavorites([FromRoute] int userId, DTOs.FavoriteNew favoriteNew)
    {
        var authorizationError = this.AuthorizeUserOrAdmin(userId);
        if (authorizationError != null)
            return authorizationError;
        return await _service.AddToFavoritesAsync(userId, favoriteNew.Product) switch
        {
            FavoriteAddResult.Success => NoContent(),
            FavoriteAddResult.UserNotFound => NotFound("Указанного пользователя не существует"),
            FavoriteAddResult.ProductNotFound => NotFound("Указанного товара не существует"),
            _ => throw new InvalidOperationException()
        };
    }
}
