using Microsoft.AspNetCore.Mvc;
using Paxera.Application.DTOs;
using Paxera.Application.Interfaces;

namespace Paxera.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsageController : ControllerBase
{
    private readonly IUsageService _usageService;

    public UsageController(IUsageService usageService)
    {
        _usageService = usageService;
    }

    [HttpPost("report")]
    public async Task<ActionResult<UsageReportResponse>> ReportUsage([FromBody] UsageReportRequest request)
    {
        if (request.UsageCount <= 0)
        {
            return BadRequest(new { message = "Usage count must be positive" });
        }

        var result = await _usageService.ReportUsageAsync(request);
        
        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }
}
