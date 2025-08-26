using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using UserManagementAPI.Models;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        public static Dictionary<int, User> users = new();
        public static int nextId = 1;

        private readonly ILogger<UsersController> _logger;

        public UsersController(ILogger<UsersController> logger)
        {
            _logger = logger;
        }

        // CREATE: POST /api/users
        [Authorize]
        [HttpPost]
        public IActionResult CreateUser([FromBody] User newUser)
        {
            _logger.LogInformation("Received request to create user: {Username}", newUser.Username);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid user model received for creation.");
                return BadRequest(ModelState);
            }

            newUser.Id = nextId++;
            users[newUser.Id] = newUser;

            _logger.LogInformation("User created successfully with ID: {Id}", newUser.Id);
            return CreatedAtAction(nameof(GetUserById), new { id = newUser.Id }, newUser);
        }

        // READ ALL: GET /api/users
        [Authorize]
        [HttpGet]
        public IActionResult GetAllUsers()
        {
            _logger.LogInformation("Retrieving all users. Total count: {Count}", users.Count);
            return Ok(users.Values);
        }

        // READ ONE: GET /api/users/{id}
        [Authorize]
        [HttpGet("{id:int}")]
        public IActionResult GetUserById(int id)
        {
            _logger.LogInformation("Fetching user with ID: {Id}", id);

            if (!users.TryGetValue(id, out var user))
            {
                _logger.LogWarning("User with ID {Id} not found.", id);
                return NotFound();
            }

            return Ok(user);
        }

        // UPDATE: PUT /api/users/{id}
        [Authorize]
        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, [FromBody] User updatedUser)
        {
            _logger.LogInformation("Received request to update user with ID: {Id}", id);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid user model received for update.");
                return BadRequest(ModelState);
            }

            if (!users.TryGetValue(id, out var existingUser))
            {
                _logger.LogWarning("User with ID {Id} not found for update.", id);
                return NotFound();
            }

            existingUser.Username = updatedUser.Username;
            existingUser.Email = updatedUser.Email;
            existingUser.FullName = updatedUser.FullName;

            _logger.LogInformation("User with ID {Id} updated successfully.", id);
            return NoContent();
        }

        // DELETE: DELETE /api/users/{id}
        [Authorize]
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            _logger.LogInformation("Received request to delete user with ID: {Id}", id);

            if (!users.ContainsKey(id))
            {
                _logger.LogWarning("User with ID {Id} not found for deletion.", id);
                return NotFound();
            }

            users.Remove(id);
            _logger.LogInformation("User with ID {Id} deleted successfully.", id);
            return NoContent();
        }

        // SEARCH: GET /api/users/search?query=...
        [HttpGet("search")]
        public IActionResult SearchUsers([FromQuery] string query)
        {
            _logger.LogInformation("Searching users with query: {Query}", query);

            if (string.IsNullOrWhiteSpace(query))
            {
                _logger.LogWarning("Empty search query received.");
                return BadRequest("Search query cannot be empty.");
            }

            var results = users.Values
                .Where(u => u.Username.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                            u.FullName.Contains(query, StringComparison.OrdinalIgnoreCase))
                .ToList();

            _logger.LogInformation("Search completed. Found {Count} matching users.", results.Count);
            return Ok(results);
        }
    }
}

