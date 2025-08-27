using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Text;
using System.Text.Json;
using UserApi.Data;
using UserApi.DTOs;
using Xunit;

namespace UserApi.Tests;

public class UsersControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public UsersControllerTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // Replace the real DbContext with an in-memory one for testing
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));
                
                if (descriptor != null)
                    services.Remove(descriptor);

                services.AddDbContext<ApplicationDbContext>(options =>
                {
                    options.UseInMemoryDatabase("TestDatabase");
                });
            });
        });

        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task GetUsers_ReturnsEmptyList_WhenNoUsersExist()
    {
        // Act
        var response = await _client.GetAsync("/api/users");
        
        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<UserListResponse>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
        
        Assert.NotNull(result);
        Assert.Empty(result.Users);
        Assert.Equal(0, result.TotalCount);
    }

    [Fact]
    public async Task CreateUser_ReturnsCreatedUser_WhenValidDataProvided()
    {
        // Arrange
        var createUserDto = new CreateUserDto
        {
            Username = "testuser",
            Email = "test@example.com",
            Password = "TestPass123"
        };
        
        var json = JsonSerializer.Serialize(createUserDto);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PostAsync("/api/users", content);
        
        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        
        var responseContent = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<UserDto>(responseContent, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
        
        Assert.NotNull(result);
        Assert.Equal(createUserDto.Username, result.Username);
        Assert.Equal(createUserDto.Email, result.Email);
        Assert.True(result.Id > 0);
    }

    [Fact]
    public async Task CreateUser_ReturnsConflict_WhenUsernameAlreadyExists()
    {
        // Arrange
        var createUserDto = new CreateUserDto
        {
            Username = "duplicateuser",
            Email = "user1@example.com",
            Password = "TestPass123"
        };
        
        var json = JsonSerializer.Serialize(createUserDto);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Create first user
        await _client.PostAsync("/api/users", content);

        // Try to create second user with same username
        createUserDto.Email = "user2@example.com";
        json = JsonSerializer.Serialize(createUserDto);
        content = new StringContent(json, Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PostAsync("/api/users", content);
        
        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task GetUser_ReturnsUser_WhenUserExists()
    {
        // Arrange
        var createUserDto = new CreateUserDto
        {
            Username = "getuser",
            Email = "get@example.com",
            Password = "TestPass123"
        };
        
        var json = JsonSerializer.Serialize(createUserDto);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var createResponse = await _client.PostAsync("/api/users", content);
        var createdUser = JsonSerializer.Deserialize<UserDto>(await createResponse.Content.ReadAsStringAsync(), 
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        // Act
        var response = await _client.GetAsync($"/api/users/{createdUser!.Id}");
        
        // Assert
        response.EnsureSuccessStatusCode();
        var responseContent = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<UserDto>(responseContent, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
        
        Assert.NotNull(result);
        Assert.Equal(createdUser.Id, result.Id);
        Assert.Equal(createdUser.Username, result.Username);
    }

    [Fact]
    public async Task GetUser_ReturnsNotFound_WhenUserDoesNotExist()
    {
        // Act
        var response = await _client.GetAsync("/api/users/999");
        
        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UpdateUser_ReturnsUpdatedUser_WhenValidDataProvided()
    {
        // Arrange
        var createUserDto = new CreateUserDto
        {
            Username = "updateuser",
            Email = "update@example.com",
            Password = "TestPass123"
        };
        
        var json = JsonSerializer.Serialize(createUserDto);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var createResponse = await _client.PostAsync("/api/users", content);
        var createdUser = JsonSerializer.Deserialize<UserDto>(await createResponse.Content.ReadAsStringAsync(), 
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        var updateUserDto = new UpdateUserDto
        {
            Username = "updateduser",
            Score = 100
        };
        
        json = JsonSerializer.Serialize(updateUserDto);
        content = new StringContent(json, Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PutAsync($"/api/users/{createdUser!.Id}", content);
        
        // Assert
        response.EnsureSuccessStatusCode();
        var responseContent = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<UserDto>(responseContent, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
        
        Assert.NotNull(result);
        Assert.Equal(updateUserDto.Username, result.Username);
        Assert.Equal(updateUserDto.Score, result.Score);
    }

    [Fact]
    public async Task DeleteUser_ReturnsNoContent_WhenUserExists()
    {
        // Arrange
        var createUserDto = new CreateUserDto
        {
            Username = "deleteuser",
            Email = "delete@example.com",
            Password = "TestPass123"
        };
        
        var json = JsonSerializer.Serialize(createUserDto);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var createResponse = await _client.PostAsync("/api/users", content);
        var createdUser = JsonSerializer.Deserialize<UserDto>(await createResponse.Content.ReadAsStringAsync(), 
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        // Act
        var response = await _client.DeleteAsync($"/api/users/{createdUser!.Id}");
        
        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        
        // Verify user is actually deleted
        var getResponse = await _client.GetAsync($"/api/users/{createdUser.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }
} 