using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pr4VVG_API.Services;
using DTOs = Pr4.Common.DTOs;

namespace Pr4VVG_API.Controllers;

[Route("api/order")]
[ApiController]
[Authorize]
public class OrderController : ControllerBase
{
    private readonly OrderService _service;

    public OrderController(OrderService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetOrders([FromQuery] int? user)
    {
        if (!this.TryGetUserId(out var currentUserId))
            return Unauthorized(new { message = "Этот метод доступен только авторизованным пользователям" });

        if (!User.IsAdmin())
        {
            if (!user.HasValue)
                return BadRequest("Необходимо указать параметр user");
            if (user.Value != currentUserId)
                return StatusCode(StatusCodes.Status403Forbidden,
                    new { message = "Пользователь может просматривать только свои заказы" });
        }

        var orders = await _service.GetOrdersAsync(user);
        return Ok(orders);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        if (!this.TryGetUserId(out var currentUserId))
            return Unauthorized(new { message = "Этот метод доступен только авторизованным пользователям" });

        var order = await _service.GetByIdAsync(id);
        if (!order.HasValue)
            return NotFound("Указанного заказа не существует");

        if (order.Value.User.Id != currentUserId && !User.IsAdmin())
            return StatusCode(StatusCodes.Status403Forbidden,
                new { message = "Пользователь может просматривать только свои заказы" });

        return Ok(order.Value);
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder(DTOs.OrderNew request)
    {
        if (!this.TryGetUserId(out var currentUserId))
            return Unauthorized(new { message = "Этот метод доступен только авторизованным пользователям" });

        var (order, error) = await _service.CreateAsync(currentUserId, request);
        if (error != null)
            return BadRequest(error);

        return CreatedAtAction(nameof(GetById), new { id = order!.Value.Id }, order.Value);
    }

    [HttpPatch("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> PatchOrder([FromRoute] int id, DTOs.OrderPatch patch)
    {
        var (order, notFound, badRequestError) = await _service.PatchAsync(id, patch);
        if (notFound)
            return NotFound("Указанного заказа не существует");
        if (badRequestError != null)
            return BadRequest(badRequestError);

        return Ok(order!.Value);
    }
}
