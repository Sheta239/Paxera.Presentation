using Microsoft.AspNetCore.Mvc;
using Paxera.Application.DTOs;
using Paxera.Application.Interfaces;

namespace Paxera.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly IUsageService _usageService;

    public CustomersController(IUsageService usageService)
    {
        _usageService = usageService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CustomerDto>>> GetAllCustomers()
    {
        var customers = await _usageService.GetAllCustomersAsync();
        return Ok(customers);
    }
}
