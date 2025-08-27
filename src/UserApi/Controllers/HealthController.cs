using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserApi.Data;
using Swashbuckle.AspNetCore.Annotations;

namespace UserApi.Controllers;

[ApiController]
[Route("[controller]")]
[ApiVersion("1.0")]
[SwaggerTag("Health check and system status")]
public class HealthController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<HealthController> _logger;

    public HealthController(ApplicationDbContext context, ILogger<HealthController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Basic health check endpoint
    /// </summary>
    [HttpGet]
    [SwaggerOperation(Summary = "Health check", Description = "Basic health check endpoint")]
    [SwaggerResponse(200, "Service is healthy")]
    public IActionResult Get()
    {
        return Ok(new
        {
            Status = "Healthy",
            Timestamp = DateTime.UtcNow,
            Version = "1.0.0",
            Environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Unknown",
            Database = new
            {
                Host = Environment.GetEnvironmentVariable("MYSQL_HOST") ?? "Unknown",
                Port = Environment.GetEnvironmentVariable("MYSQL_PORT") ?? "Unknown",
                Database = Environment.GetEnvironmentVariable("MYSQL_DATABASE") ?? "Unknown",
                User = Environment.GetEnvironmentVariable("MYSQL_USER") ?? "Unknown"
            }
        });
    }

    /// <summary>
    /// Detailed health check including database connectivity
    /// </summary>
    [HttpGet("detailed")]
    [SwaggerOperation(Summary = "Detailed health check", Description = "Health check including database connectivity")]
    [SwaggerResponse(200, "Service is healthy")]
    [SwaggerResponse(503, "Service is unhealthy")]
    public async Task<IActionResult> GetDetailed()
    {
        var healthStatus = new Dictionary<string, object>
        {
            ["Status"] = "Healthy",
            ["Timestamp"] = DateTime.UtcNow,
            ["Version"] = "1.0.0",
            ["Environment"] = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Unknown",
            ["Checks"] = new Dictionary<string, object>()
        };

        try
        {
            // Check database connectivity
            var canConnect = await _context.Database.CanConnectAsync();
            var checks = (Dictionary<string, object>)healthStatus["Checks"];
            checks["Database"] = new
            {
                Status = canConnect ? "Healthy" : "Unhealthy",
                Connected = canConnect,
                Database = _context.Database.GetDbConnection().Database
            };

            if (!canConnect)
            {
                healthStatus["Status"] = "Unhealthy";
                return StatusCode(503, healthStatus);
            }

            // Check if we can execute a simple query
            try
            {
                var userCount = await _context.Users.CountAsync();
                checks["DatabaseQuery"] = new
                {
                    Status = "Healthy",
                    UserCount = userCount
                };
            }
            catch (Exception ex)
            {
                healthStatus["Checks"] = new Dictionary<string, object>
                {
                    ["DatabaseQuery"] = new
                    {
                        Status = "Unhealthy",
                        Error = ex.Message
                    }
                };
                healthStatus["Status"] = "Unhealthy";
            }

            _logger.LogInformation("Health check completed successfully");
            return Ok(healthStatus);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Health check failed");
            healthStatus["Status"] = "Unhealthy";
            healthStatus["Checks"] = new Dictionary<string, object>
            {
                ["Exception"] = new
                {
                    Status = "Unhealthy",
                    Error = ex.Message
                }
            };
            
            return StatusCode(503, healthStatus);
        }
    }
} 