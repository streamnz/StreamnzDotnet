using System.Diagnostics;
using Microsoft.AspNetCore.Http.Extensions;
using Serilog;

namespace UserApi.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var requestPath = context.Request.GetDisplayUrl();
        var method = context.Request.Method;
        var userAgent = context.Request.Headers.UserAgent.ToString();
        var ipAddress = context.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
        
        // Log the incoming request
        _logger.LogInformation(
            "HTTP {Method} {RequestPath} started from {IpAddress} | User-Agent: {UserAgent}",
            method, requestPath, ipAddress, userAgent);

        try
        {
            // Continue with the request pipeline
            await _next(context);
            
            stopwatch.Stop();
            
            // Log the completed request with response details
            _logger.LogInformation(
                "HTTP {Method} {RequestPath} completed with status {StatusCode} in {ElapsedMs}ms",
                method, requestPath, context.Response.StatusCode, stopwatch.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            
            // Log the failed request
            _logger.LogError(ex,
                "HTTP {Method} {RequestPath} failed with status {StatusCode} in {ElapsedMs}ms",
                method, requestPath, context.Response.StatusCode, stopwatch.ElapsedMilliseconds);
            
            throw;
        }
    }
} 