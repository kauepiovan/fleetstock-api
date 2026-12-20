using Microsoft.AspNetCore.Mvc;

namespace FleetStock.Api.Controllers;

[ApiController]
[Route("health")]
public class HealthController : ControllerBase
{
    [HttpGet(Name = "GetHealth")]
    public IActionResult Get()
    {
        return Ok(new { status = "Healthy" });
    }

}
