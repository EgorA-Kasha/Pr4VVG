using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pr4VVG_API.Services;
using System.Security.Claims;

namespace Pr4VVG_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FavoriteController : Controller
    {
        private readonly FavoriteService _service;
        [HttpGet("favorite")]
        [Authorize]
        public async Task<IActionResult> GetMyOrders()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized(new { message = "Не удалось определить пользователя. Неверный токен." });
            }
            var myFavorites = await _service.GetAllByUserIdAsync(userId);
            return Ok(myFavorites);
        }
    }
}
