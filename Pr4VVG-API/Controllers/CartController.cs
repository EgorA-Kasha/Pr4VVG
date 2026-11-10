using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pr4VVG_API.Services;
using System.Security.Claims;

namespace Pr4VVG_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly CartService _service;

        public CartController(CartService service) => _service = service;

        private bool TryGetUserId(out int userId)
        {
            userId = 0;
            var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return !string.IsNullOrEmpty(claim) && int.TryParse(claim, out userId);
        }
        [HttpGet]
        public async Task<IActionResult> GetMyCart()
        {
            if (!TryGetUserId(out int userId))
                return Unauthorized(new { message = "Не удалось определить пользователя. Неверный токен." });

            var myCart = await _service.GetAllByUserIdAsync(userId);
            return Ok(myCart);
        }
        [HttpPost("{productId:int}")]
        public async Task<IActionResult> Add(int productId)
        {
            if (!TryGetUserId(out int userId))
                return Unauthorized(new { message = "Не удалось определить пользователя." });

            var item = await _service.AddCartItemAsync(userId, productId);
            if (item is null)
                return NotFound(new { message = $"Товар с id={productId} не найден." });

            return Ok(item);
        }
        [HttpPatch("{cartItemId:int}/minus")]
        public async Task<IActionResult> Minus(int cartItemId)
        {
            var ok = await _service.MinusCartItemAsync(cartItemId);
            return ok
                ? NoContent()
                : NotFound(new { message = $"Позиция корзины с id={cartItemId} не найдена." });
        }
        [HttpDelete("{cartItemId:int}")]
        public async Task<IActionResult> Delete(int cartItemId)
        {
            var ok = await _service.DeleteCartItemAsync(cartItemId);
            return ok
                ? NoContent()
                : NotFound(new { message = $"Позиция корзины с id={cartItemId} не найдена." });
        }
    }
}
