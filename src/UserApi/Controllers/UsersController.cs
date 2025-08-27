using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserApi.Data;
using UserApi.DTOs;
using UserApi.Models;
using AutoMapper;
using Swashbuckle.AspNetCore.Annotations;

namespace UserApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[ApiVersion("1.0")]
[SwaggerTag("User management operations")]
public class UsersController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<UsersController> _logger;

    public UsersController(ApplicationDbContext context, IMapper mapper, ILogger<UsersController> logger)
    {
        _context = context;
        _mapper = mapper;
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
            var query = _context.Users.AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(u => 
                    u.Username.Contains(searchTerm) || 
                    u.Email.Contains(searchTerm));
            }

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

            var users = await query
                .OrderBy(u => u.Username)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var userDtos = _mapper.Map<List<UserDto>>(users);

            var response = new UserListResponse
            {
                Users = userDtos,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalPages = totalPages
            };

            _logger.LogInformation("Retrieved {Count} users from page {Page}", users.Count, pageNumber);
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
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                _logger.LogWarning("User with ID {Id} not found", id);
                return NotFound();
            }

            var userDto = _mapper.Map<UserDto>(user);
            return Ok(userDto);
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
            // Check if username or email already exists
            if (await _context.Users.AnyAsync(u => u.Username == createUserDto.Username))
            {
                return Conflict("Username already exists");
            }

            if (await _context.Users.AnyAsync(u => u.Email == createUserDto.Email))
            {
                return Conflict("Email already exists");
            }

            var user = _mapper.Map<User>(createUserDto);
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var userDto = _mapper.Map<UserDto>(user);
            
            _logger.LogInformation("Created new user with ID {Id} and username {Username}", user.Id, user.Username);
            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, userDto);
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
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                _logger.LogWarning("User with ID {Id} not found for update", id);
                return NotFound();
            }

            // Check for conflicts if updating username or email
            if (!string.IsNullOrEmpty(updateUserDto.Username) && updateUserDto.Username != user.Username)
            {
                if (await _context.Users.AnyAsync(u => u.Username == updateUserDto.Username))
                {
                    return Conflict("Username already exists");
                }
            }

            if (!string.IsNullOrEmpty(updateUserDto.Email) && updateUserDto.Email != user.Email)
            {
                if (await _context.Users.AnyAsync(u => u.Email == updateUserDto.Email))
                {
                    return Conflict("Email already exists");
                }
            }

            // Update only the provided fields
            if (!string.IsNullOrEmpty(updateUserDto.Username))
                user.Username = updateUserDto.Username;
            if (!string.IsNullOrEmpty(updateUserDto.Email))
                user.Email = updateUserDto.Email;
            if (!string.IsNullOrEmpty(updateUserDto.Password))
                user.Password = BCrypt.Net.BCrypt.HashPassword(updateUserDto.Password);
            if (updateUserDto.Score.HasValue)
                user.Score = updateUserDto.Score.Value;
            if (updateUserDto.WalletAddress != null)
                user.WalletAddress = updateUserDto.WalletAddress;
            if (updateUserDto.WalletType != null)
                user.WalletType = updateUserDto.WalletType;
            if (updateUserDto.BindTime.HasValue)
                user.BindTime = updateUserDto.BindTime.Value;

            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var userDto = _mapper.Map<UserDto>(user);
            
            _logger.LogInformation("Updated user with ID {Id}", id);
            return Ok(userDto);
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
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                _logger.LogWarning("User with ID {Id} not found for deletion", id);
                return NotFound();
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Deleted user with ID {Id} and username {Username}", id, user.Username);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting user with ID {Id}", id);
            throw;
        }
    }
} 