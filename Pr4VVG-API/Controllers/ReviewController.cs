using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pr4VVG_API.Services;
using DTOs = Pr4.Common.DTOs;

namespace Pr4VVG_API.Controllers;

[ApiController]
[Route("api/review")]
public class ReviewController : ControllerBase
{
    private readonly ReviewService _service;

    public ReviewController(ReviewService service) => _service = service;

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateReview(DTOs.ReviewNew request)
    {
        if (!this.TryGetUserId(out var userId))
            return Unauthorized(new { message = "Этот метод доступен только авторизованным пользователям" });

        if (request.Rating is < 1 or > 5)
            return BadRequest("Оценка должна быть от 1 до 5");

        var (review, error) = await _service.CreateAsync(userId, request);
        return error switch
        {
            ReviewCreateError.None => StatusCode(StatusCodes.Status201Created, review!.Value),
            ReviewCreateError.ProductNotFound => BadRequest("Указанного товара не существует"),
            ReviewCreateError.UserNotFound => BadRequest("Указанного пользователя не существует"),
            ReviewCreateError.AlreadyExists => BadRequest("Вы уже оставили отзыв на этот товар"),
            _ => throw new InvalidOperationException()
        };
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteReview([FromRoute] int id)
    {
        var ok = await _service.DeleteAsync(id);
        return ok
            ? NoContent()
            : NotFound("Указанного отзыва не существует");
    }
}
