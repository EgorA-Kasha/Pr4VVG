using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pr4VVG_API.Services;
using DTOs = Pr4.Common.DTOs;

namespace Pr4VVG_API.Controllers;

[ApiController]
[Route("api/pickup_point")]
public class PickupPointController : ControllerBase
{
    private readonly PickupPointService _service;

    public PickupPointController(PickupPointService service) => _service = service;

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> ListPickupPoints()
    {
        var pickupPoints = await _service.GetPickupPoints();
        return Ok(pickupPoints);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreatePickupPoint(DTOs.PickupPointNew pickupPointNew)
    {
        var pickupPoint = await _service.CreatePickupPoint(pickupPointNew.Name, pickupPointNew.Address);
        return CreatedAtAction(nameof(ListPickupPoints), new { id = pickupPoint.Id }, pickupPoint);
    }

    [HttpPatch("{pickupPointId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ModifyPickupPoint([FromRoute] int pickupPointId, DTOs.PickupPointPatch patch)
    {
        var pickupPoint = await _service.ModifyPickupPoint(pickupPointId, patch);
        return pickupPoint.HasValue
            ? Ok(pickupPoint.Value)
            : NotFound("Указанного пункта выдачи не существует");
    }
}
