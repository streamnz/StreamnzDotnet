using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Http.Extensions;
using Serilog;

namespace UserApi.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception occurred while processing {RequestMethod} {RequestUrl}",
                context.Request.Method, context.Request.GetDisplayUrl());

            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/problem+json";
        
        var statusCode = exception switch
        {
            ArgumentException => HttpStatusCode.BadRequest,
            InvalidOperationException => HttpStatusCode.BadRequest,
            UnauthorizedAccessException => HttpStatusCode.Unauthorized,
            _ => HttpStatusCode.InternalServerError
        };

        context.Response.StatusCode = (int)statusCode;

        var problemDetails = new
        {
            Status = context.Response.StatusCode,
            Title = GetTitle(exception),
            Detail = exception.Message,
            TraceId = context.TraceIdentifier,
            Instance = context.Request.Path
        };

        var json = JsonSerializer.Serialize(problemDetails, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }

    private static string GetTitle(Exception exception)
    {
        return exception switch
        {
            ArgumentException => "Invalid Argument",
            InvalidOperationException => "Invalid Operation",
            UnauthorizedAccessException => "Unauthorized",
            _ => "Internal Server Error"
        };
    }
} 