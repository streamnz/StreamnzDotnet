using Microsoft.AspNetCore.Mvc;
using UserApi.DTOs;
using UserApi.Services;
using Swashbuckle.AspNetCore.Annotations;

namespace UserApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[ApiVersion("1.0")]
[SwaggerTag("User management operations")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<UsersController> _logger;

    public UsersController(IUserService userService, ILogger<UsersController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    /// <summary>
    /// Get all users with optional pagination and filtering
    /// </summary>
    [HttpGet]
    [SwaggerOperation(Summary = "Get all users", Description = "Retrieves a list of users with optional pagination")]
    [SwaggerResponse(200, "Success", typeof(UserListResponse))]
    [SwaggerResponse(400, "Bad Request")]
    public async Task<ActionResult<UserListResponse>> GetUsers(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? searchTerm = null)
    {
        try
        {
            var response = await _userService.GetUsersAsync(pageNumber, pageSize, searchTerm);
            _logger.LogInformation("Retrieved {Count} users from page {Page}", response.Users.Count, pageNumber);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving users");
            throw;
        }
    }

    /// <summary>
    /// Get a user by ID
    /// </summary>
    [HttpGet("{id}")]
    [SwaggerOperation(Summary = "Get user by ID", Description = "Retrieves a specific user by their ID")]
    [SwaggerResponse(200, "Success", typeof(UserDto))]
    [SwaggerResponse(404, "User not found")]
    public async Task<ActionResult<UserDto>> GetUser(int id)
    {
        try
        {
            var user = await _userService.GetUserByIdAsync(id);

            if (user == null)
            {
                _logger.LogWarning("User with ID {Id} not found", id);
                return NotFound();
            }

            return Ok(user);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user with ID {Id}", id);
            throw;
        }
    }

    /// <summary>
    /// Create a new user
    /// </summary>
    [HttpPost]
    [SwaggerOperation(Summary = "Create user", Description = "Creates a new user")]
    [SwaggerResponse(201, "User created", typeof(UserDto))]
    [SwaggerResponse(400, "Bad Request")]
    [SwaggerResponse(409, "Username or email already exists")]
    public async Task<ActionResult<UserDto>> CreateUser(CreateUserDto createUserDto)
    {
        try
        {
            var user = await _userService.CreateUserAsync(createUserDto);
            _logger.LogInformation("Created new user with ID {Id} and username {Username}", user.Id, user.Username);
            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating user");
            throw;
        }
    }

    /// <summary>
    /// Update an existing user
    /// </summary>
    [HttpPut("{id}")]
    [SwaggerOperation(Summary = "Update user", Description = "Updates an existing user")]
    [SwaggerResponse(200, "User updated", typeof(UserDto))]
    [SwaggerResponse(400, "Bad Request")]
    [SwaggerResponse(404, "User not found")]
    [SwaggerResponse(409, "Username or email already exists")]
    public async Task<IActionResult> UpdateUser(int id, UpdateUserDto updateUserDto)
    {
        try
        {
            var user = await _userService.UpdateUserAsync(id, updateUserDto);
            _logger.LogInformation("Updated user with ID {Id}", id);
            return Ok(user);
        }
        catch (InvalidOperationException ex)
        {
            if (ex.Message.Contains("not found"))
            {
                _logger.LogWarning("User with ID {Id} not found for update", id);
                return NotFound();
            }
            return Conflict(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user with ID {Id}", id);
            throw;
        }
    }

    /// <summary>
    /// Delete a user
    /// </summary>
    [HttpDelete("{id}")]
    [SwaggerOperation(Summary = "Delete user", Description = "Deletes a user by ID")]
    [SwaggerResponse(204, "User deleted")]
    [SwaggerResponse(404, "User not found")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        try
        {
            var deleted = await _userService.DeleteUserAsync(id);
            
            if (!deleted)
            {
                _logger.LogWarning("User with ID {Id} not found for deletion", id);
                return NotFound();
            }

            _logger.LogInformation("Deleted user with ID {Id}", id);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting user with ID {Id}", id);
            throw;
        }
    }
} 