using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using DbContext = PeopleCore.Infrastructure.Data.DbContext;

namespace PeopleCore.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController(DbContext context, IAuthenticationSchemeProvider schemes) : ControllerBase
{
    [HttpGet("")]
    public IActionResult GetHealth()
    {
        return Ok(new
        {
            status = "Healthy",
            timestamp = DateTime.UtcNow
        });
    }

    [HttpGet("db")]
    public async Task<IActionResult> GetDatabaseHealth()
    {
        try
        {
            await context.Database.CanConnectAsync();
            return Ok(new
            {
                status = "Database Healthy",
                timestamp = DateTime.UtcNow
            });
        }
        catch (Exception)
        {
            return StatusCode(500, new
            {
                status = "Unhealthy",
                timestamp = DateTime.UtcNow
            });
        }
    }
    
    [HttpGet("auth")]
    public async Task<IActionResult> GetAuthHealth()
    {
        var scheme = await schemes.GetDefaultAuthenticateSchemeAsync();
        var healthy = scheme?.Name == IdentityConstants.ApplicationScheme;
        var response = new
        {
            status = healthy ? "Auth Healthy" : "Auth Unhealthy",
            timestamp = DateTime.UtcNow,
            scheme = scheme?.Name
        };
        return healthy ? Ok(response) : StatusCode(503, response);
    }
}
