using Microsoft.AspNetCore.Mvc;
using Paxera.Application.DTOs;
using Paxera.Application.Interfaces;

namespace Paxera.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlanController : ControllerBase
{
    private readonly IUsageService _usageService;

    public PlanController(IUsageService usageService)
    {
        _usageService = usageService;
    }

    [HttpGet("status/{customerId}")]
    public async Task<ActionResult<PlanStatusResponse>> GetPlanStatus(Guid customerId)
    {
        var result = await _usageService.GetPlanStatusAsync(customerId);
        
        if (result == null)
        {
            return NotFound(new { message = "Customer or plan not found" });
        }

        return Ok(result);
    }
}
