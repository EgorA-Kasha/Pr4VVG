using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pr4VVG_API.Services;
using DTOs = Pr4.Common.DTOs;

namespace Pr4VVG_API.Controllers;

[ApiController]
[Route("api/user")]
public class UserController : ControllerBase
{
    private readonly UserService _service;

    public UserController(UserService service) => _service = service;

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register(DTOs.UserLoginRegister request)
    {
        var (answer, error) = await _service.RegisterAsync(request);
        if (error != null)
            return BadRequest(error);

        return StatusCode(StatusCodes.Status201Created, answer!.Value);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(DTOs.UserLoginRegister request)
    {
        var answer = await _service.LoginAsync(request);
        if (!answer.HasValue)
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "Неверный логин или пароль" });

        return StatusCode(StatusCodes.Status201Created, answer.Value);
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> GetMe()
    {
        if (!this.TryGetUserId(out var userId))
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "Нет данных авторизации" });

        var user = await _service.GetByIdAsync(userId);
        return user.HasValue
            ? Ok(user.Value)
            : NotFound("Пользователь не найден");
    }
}
