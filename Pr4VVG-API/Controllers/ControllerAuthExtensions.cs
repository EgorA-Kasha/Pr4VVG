using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace Pr4VVG_API.Controllers;

internal static class ControllerAuthExtensions
{
    public static bool TryGetUserId(this ControllerBase controller, out int userId)
    {
        var claim = controller.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(claim, out userId);
    }

    public static bool IsAdmin(this ClaimsPrincipal user) =>
        user.IsInRole("Admin") || user.FindFirst("role")?.Value == "Admin";

    /// <summary>
    /// Проверяет, что текущий пользователь авторизован и является либо целевым пользователем, либо администратором.
    /// </summary>
    public static ActionResult? AuthorizeUserOrAdmin(this ControllerBase controller, int targetUserId)
    {
        if (!controller.TryGetUserId(out var currentUserId))
            return controller.Unauthorized(new { message = "Этот метод доступен только авторизованным пользователям" });

        if (currentUserId != targetUserId && !controller.User.IsAdmin())
            return controller.StatusCode(StatusCodes.Status403Forbidden,
                new { message = "Недостаточно прав для работы с данными другого пользователя" });

        return null;
    }
}
