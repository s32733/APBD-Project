using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RevenueRecognition.Api.Models;
using RevenueRecognition.Api.Services;

namespace RevenueRecognition.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/revenue")]
public class RevenueController(RevenueService revenue) : ControllerBase
{
    [HttpGet("current")]
    public async Task<ActionResult<RevenueResponse>> Current([FromQuery] int? productId,
        [FromQuery] string? currency = "PLN")
    {
        return Ok(await revenue.CurrentAsync(productId, currency));
    }
    

    [HttpGet("predicted")]
    public async Task<ActionResult<RevenueResponse>> Predicted(
        [FromQuery] int? productId,
        [FromQuery] DateTime? untilDate,
        [FromQuery] string? currency = "PLN")
    {
        return Ok(await revenue.PredictedAsync(productId, untilDate, currency));
    }
    
}