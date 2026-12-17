using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pr4VVG_API.Models;

namespace Pr4VVG_API.Controllers;

[ApiController]
public class EnumController : ControllerBase
{
    private readonly MarketplaceContext _context;

    public EnumController(MarketplaceContext context) => _context = context;

    [HttpGet("api/role")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetRoles()
    {
        var roles = await _context.Roles
            .AsNoTracking()
            .Select(r => r.Name)
            .ToListAsync();
        return Ok(roles);
    }

    [HttpGet("api/order_status")]
    [AllowAnonymous]
    public async Task<IActionResult> GetOrderStatuses()
    {
        var statuses = await _context.OrderStatuses
            .AsNoTracking()
            .Select(s => s.Name)
            .ToListAsync();
        return Ok(statuses);
    }

    [HttpGet("api/delivery_method")]
    [AllowAnonymous]
    public async Task<IActionResult> GetDeliveryMethods()
    {
        var methods = await _context.DeliveryMethods
            .AsNoTracking()
            .Select(d => d.Name)
            .ToListAsync();
        return Ok(methods);
    }
}
