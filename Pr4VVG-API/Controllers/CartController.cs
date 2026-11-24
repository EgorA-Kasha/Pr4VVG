using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pr4VVG_API.Services;

namespace Pr4VVG_API.Controllers
{
    [ApiController]
    [Route("api/user/{userId:int}/cart")]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly CartService _service;

        public CartController(CartService service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> GetMyCart([FromRoute] int userId)
        {
            var authorizationError = this.AuthorizeUserOrAdmin(userId);
            if (authorizationError != null)
                return authorizationError;
            var myCart = await _service.GetCartByUserIdAsync(userId);
            return Ok(myCart);
        }

        [HttpDelete("{productId:int}")]
        public async Task<IActionResult> Delete([FromRoute] int userId, [FromRoute] int productId)
        {
            var authorizationError = this.AuthorizeUserOrAdmin(userId);
            if (authorizationError != null)
                return authorizationError;
            var ok = await _service.SetCartProductQuantityAsync(userId, productId, 0);
            return ok
                ? NoContent()
                : throw new NotImplementedException("SetCartProductQuantityAsync не возвращает ошибку при таких вводных");
        }
        
        [HttpPut("{productId:int}")]
        public async Task<IActionResult> Put([FromRoute] int userId, [FromRoute] int productId, DTOs.CartLineNew cartLine)
        {
            var authorizationError = this.AuthorizeUserOrAdmin(userId);
            if (authorizationError != null)
                return authorizationError;
            var ok = await _service.SetCartProductQuantityAsync(userId, productId, cartLine.Count);
            return ok
                ? NoContent()
                : BadRequest("Указанного товара не существует");
        }
    }
}
