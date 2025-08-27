using UserApi.Data;
using UserApi.Middleware;
using UserApi.Validators;
using UserApi.Services;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.OpenApi.Models;
using System.Reflection;

namespace UserApi;

public partial class Program
{
    public static void Main(string[] args)
    {
        // Load environment variables from .env file
        var envPath = Path.Combine(Directory.GetCurrentDirectory(), ".env");
        var rootEnvPath = Path.Combine(Directory.GetCurrentDirectory(), "..", "..", ".env");
        
        if (File.Exists(envPath))
        {
            Console.WriteLine($"Loading environment variables from: {envPath}");
            DotNetEnv.Env.Load(envPath);
        }
        else if (File.Exists(rootEnvPath))
        {
            Console.WriteLine($"Loading environment variables from root: {rootEnvPath}");
            DotNetEnv.Env.Load(rootEnvPath);
        }
        else
        {
            Console.WriteLine("No .env file found, using system environment variables");
        }
        
        // Debug: Print loaded environment variables
        Console.WriteLine($"MYSQL_HOST: {Environment.GetEnvironmentVariable("MYSQL_HOST")}");
        Console.WriteLine($"MYSQL_PORT: {Environment.GetEnvironmentVariable("MYSQL_PORT")}");
        Console.WriteLine($"MYSQL_DATABASE: {Environment.GetEnvironmentVariable("MYSQL_DATABASE")}");
        Console.WriteLine($"MYSQL_USER: {Environment.GetEnvironmentVariable("MYSQL_USER")}");
        


        var builder = WebApplication.CreateBuilder(args);

        // Force environment variables for port configuration
        Environment.SetEnvironmentVariable("ASPNETCORE_URLS", "http://localhost:5001");
        
        // Configure Kestrel to use specific ports
        builder.WebHost.ConfigureKestrel(serverOptions =>
        {
            serverOptions.ListenAnyIP(5001, listenOptions =>
            {
                listenOptions.UseConnectionLogging();
            });
        });

        // Configure Serilog
        Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container
builder.Services.AddControllers();

// Add API versioning
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new Microsoft.AspNetCore.Mvc.ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
    options.ApiVersionReader = ApiVersionReader.Combine(
        new UrlSegmentApiVersionReader(),
        new HeaderApiVersionReader("x-api-version"),
        new MediaTypeApiVersionReader("x-api-version"));
});

builder.Services.AddVersionedApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});

// Add Swagger
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo 
    { 
        Title = "User API", 
        Version = "v1",
        Description = "A production-ready ASP.NET Core 8 Web API for user management"
    });
    
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    
    c.EnableAnnotations();
});

        // Add Entity Framework with MySQL
        builder.Services.AddDbContext<ApplicationDbContext>(options =>
        {
            try
            {
                // Build connection string directly from environment variables
                var host = Environment.GetEnvironmentVariable("MYSQL_HOST") ?? "localhost";
                var port = Environment.GetEnvironmentVariable("MYSQL_PORT") ?? "3306";
                var database = Environment.GetEnvironmentVariable("MYSQL_DATABASE") ?? "userapi_dev";
                var user = Environment.GetEnvironmentVariable("MYSQL_USER") ?? "root";
                var password = Environment.GetEnvironmentVariable("MYSQL_PASSWORD") ?? "password";
                
                var connectionString = $"Server={host};Port={port};Database={database};User={user};Password={password};CharSet=utf8mb4;";
                
                Log.Information("Configuring MySQL connection: {Host}:{Port}/{Database} as {User}", host, port, database, user);
                
                options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
                
                Log.Information("MySQL connection configured successfully");
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error configuring MySQL connection");
                throw;
            }
        });

// Add AutoMapper
builder.Services.AddAutoMapper(typeof(Program));

        // Add FluentValidation
        builder.Services.AddFluentValidationAutoValidation();
        builder.Services.AddScoped<IValidator<UserApi.DTOs.CreateUserDto>, CreateUserDtoValidator>();
        builder.Services.AddScoped<IValidator<UserApi.DTOs.UpdateUserDto>, UpdateUserDtoValidator>();

        // Add Services
        builder.Services.AddScoped<IUserService, UserService>();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader()
              .WithExposedHeaders("X-Pagination", "X-Total-Count")
              .SetIsOriginAllowed(origin => true);
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "User API V1");
        c.RoutePrefix = string.Empty; // Serve Swagger UI at root
        c.DocumentTitle = "User API Documentation";
        c.DefaultModelsExpandDepth(2);
        c.DefaultModelExpandDepth(2);
        // Force Swagger to use the correct port
        c.ConfigObject.AdditionalItems["servers"] = new[] { new { url = "http://localhost:5001" } };
    });
}

        // Disable HTTPS redirection for development
        // app.UseHttpsRedirection();
        app.UseCors("AllowAll");

        // Request logging middleware (add before exception handling)
        app.UseMiddleware<RequestLoggingMiddleware>();

        // Global exception handling middleware
        app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseAuthorization();
app.MapControllers();

        // Note: Database already exists, skipping EnsureCreated to avoid DDL changes
        // using (var scope = app.Services.CreateScope())
        // {
        //     var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        //     context.Database.EnsureCreated();
        // }

        Log.Information("Starting User API...");
        app.Run();
    }
} 