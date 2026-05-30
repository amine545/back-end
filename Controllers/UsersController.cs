using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;
using UserManagementAPI.Services;
using UserManagementAPI.Validation;

namespace UserManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<UsersController> _logger;

    public UsersController(IUserService userService, ILogger<UsersController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    [HttpGet]
    public ActionResult<IEnumerable<User>> GetUsers([FromQuery] int? id)
    {
        try
        {
            if (id.HasValue)
            {
                if (id.Value <= 0)
                {
                    return BadRequest(new { message = "User ID must be a positive integer." });
                }

                var user = _userService.GetUserById(id.Value);
                if (user is null)
                {
                    return NotFound(new { message = $"User with ID {id.Value} was not found." });
                }

                return Ok(user);
            }

            return Ok(_userService.GetAllUsers());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving users.");
            throw;
        }
    }

    [HttpGet("{id:int}")]
    public ActionResult<User> GetUser(int id)
    {
        try
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "User ID must be a positive integer." });
            }

            var user = _userService.GetUserById(id);
            if (user is null)
            {
                return NotFound(new { message = $"User with ID {id} was not found." });
            }

            return Ok(user);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user {UserId}.", id);
            throw;
        }
    }

    [HttpPost]
    public ActionResult<User> CreateUser([FromBody] User? user)
    {
        try
        {
            var validationErrors = UserValidator.Validate(user);
            if (validationErrors.Count > 0)
            {
                return BadRequest(new { message = "Validation failed.", errors = validationErrors });
            }

            var createdUser = _userService.CreateUser(user!);
            return CreatedAtAction(nameof(GetUser), new { id = createdUser.Id }, createdUser);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating user.");
            throw;
        }
    }

    [HttpPut("{id:int}")]
    public ActionResult<User> UpdateUser(int id, [FromBody] User? user)
    {
        try
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "User ID must be a positive integer." });
            }

            var validationErrors = UserValidator.Validate(user, isUpdate: true);
            if (validationErrors.Count > 0)
            {
                return BadRequest(new { message = "Validation failed.", errors = validationErrors });
            }

            var updatedUser = _userService.UpdateUser(id, user!);
            if (updatedUser is null)
            {
                return NotFound(new { message = $"User with ID {id} was not found." });
            }

            return Ok(updatedUser);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user {UserId}.", id);
            throw;
        }
    }

    [HttpDelete("{id:int}")]
    public IActionResult DeleteUser(int id)
    {
        try
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "User ID must be a positive integer." });
            }

            var deleted = _userService.DeleteUser(id);
            if (!deleted)
            {
                return NotFound(new { message = $"User with ID {id} was not found." });
            }

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting user {UserId}.", id);
            throw;
        }
    }

    /// <summary>
    /// GET: api/users/debug/error — triggers an exception to test error-handling middleware.
    /// </summary>
    [HttpGet("debug/error")]
    public IActionResult TriggerError()
    {
        throw new Exception("Test exception for middleware verification.");
    }
}
