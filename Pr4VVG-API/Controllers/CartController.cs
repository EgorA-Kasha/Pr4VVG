using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pr4VVG_API.Services;
using System.Security.Claims;

namespace Pr4VVG_API.Controllers
{
    public class CartController : Controller
    {
        private readonly CartService _service;
        [HttpGet("myorders")]
        [Authorize]
        public async Task<IActionResult> GetMyOrders()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized(new { message = "Не удалось определить пользователя. Неверный токен." });
            }
            var myCart = await _service.GetAllByUserIdAsync(userId);
            return Ok(myCart);
        }
    }
}
