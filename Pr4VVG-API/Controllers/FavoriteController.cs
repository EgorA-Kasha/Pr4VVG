using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pr4VVG_API.Constants;
using Pr4VVG_API.Services;
using User = Pr4VVG_API.Models.User;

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

    private ObjectResult? Authorize(int claimedUserId)
    {
        //var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        //return !string.IsNullOrEmpty(claim) && int.TryParse(claim, out userId);
        User? user = null; // fixme; см. также CartController
        if (user == null)
            return Unauthorized(new { message = "Этот метод доступен только авторизованным пользователям" });
        if (user.Id != claimedUserId && user.Role.Id != Roles.Admin)
            return Unauthorized(new { message = "Пользователь может работать только со своим избранным" });
        return null; // Успех
        // todo Наверное стоит вынести это за пределы контроллеров:
    }

    [HttpGet]
    public async Task<IActionResult> GetMyFavorites([FromRoute] int userId)
    {
        var authorizationError = Authorize(userId);
        if (authorizationError != null)
            return authorizationError;
        var myFavorites = await _service.GetFavoritesByUserIdAsync(userId);
        return Ok(myFavorites);
    }

    [HttpDelete("{productId:int}")]
    public async Task<IActionResult> Delete([FromRoute] int userId, [FromRoute] int productId)
    {
        var authorizationError = Authorize(userId);
        if (authorizationError != null)
            return authorizationError;
        var ok = await _service.RemoveFromFavoritesAsync(userId, productId);
        return ok
            ? NoContent()
            : throw new Exception("Что-то с базой"); // fixme Нормальную обработку надо сделать
    }

    [HttpPost]
    public async Task<IActionResult> AddToFavorites([FromRoute] int userId, DTOs.FavoriteNew favoriteNew)
    {
        var authorizationError = Authorize(userId);
        if (authorizationError != null)
            return authorizationError;
        var ok = await _service.AddToFavoritesAsync(userId, favoriteNew.ProductId);
        return ok
            ? NoContent()
            : BadRequest("Указанного товара не существует"); // fixme А может быть и что-то другое
    }
}
