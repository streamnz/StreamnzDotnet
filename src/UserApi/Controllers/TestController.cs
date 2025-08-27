using Microsoft.AspNetCore.Mvc;

namespace UserApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            Message = "Hello from Test Controller!",
            Timestamp = DateTime.UtcNow,
            Environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Unknown"
        });
    }

    [HttpGet("env")]
    public IActionResult GetEnvironmentVariables()
    {
        return Ok(new
        {
            MYSQL_HOST = Environment.GetEnvironmentVariable("MYSQL_HOST"),
            MYSQL_PORT = Environment.GetEnvironmentVariable("MYSQL_PORT"),
            MYSQL_DATABASE = Environment.GetEnvironmentVariable("MYSQL_DATABASE"),
            MYSQL_USER = Environment.GetEnvironmentVariable("MYSQL_USER"),
            MYSQL_PASSWORD = Environment.GetEnvironmentVariable("MYSQL_PASSWORD") != null ? "***SET***" : "NOT SET",
            ASPNETCORE_ENVIRONMENT = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
        });
    }
} 