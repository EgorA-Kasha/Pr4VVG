using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pr4VVG_API.Services;
using System.Security.Claims;

namespace Pr4VVG_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly OrderService _service;
        public OrderController(OrderService service)
        {
            _service = service;
        }
        [HttpGet("all")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll()
        {
            var orders = await _service.GetAllAsync();
            return Ok(orders);
        }
        [HttpGet("myorders")]
        [Authorize]
        public async Task<IActionResult> GetMyOrders()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized(new { message = "Не удалось определить пользователя. Неверный токен." });
            }
            var myOrders = await _service.GetAllByUserIdAsync(userId);
            return Ok(myOrders);
        }
        [HttpGet("statuses")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllStatuses()
        {
            var statuses = await _service.GetAllStatusAsync();
            return Ok(statuses);
        }
        [HttpGet("points")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllPoints()
        {
            var points = await _service.GetAllPointAsync();
            return Ok(points);
        }
        [HttpGet("methods")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllMethods()
        {
            var methods = await _service.GetAllMethodsAsync();
            return Ok(methods);
        }
    }
}