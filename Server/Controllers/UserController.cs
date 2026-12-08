using Application.Interfaces;
using Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Security.Claims;

namespace Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        // ✅ Reusable method to get current user ID from JWT claims
        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdClaim, out var userId) ? userId : 0;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserRegistrationDto dto)
        {
            try
            {
                var user = await _userService.RegisterUserAsync(dto);
                return Ok(new { Message = "Registration successful", User = user });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginDto dto)
        {
            try
            {
                var user = await _userService.LoginUserAsync(dto);
                return Ok(new { Message = "Login successful", User = user });
            }
            catch (System.Exception ex)
            {
                return Unauthorized(new { Message = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(int id)
        {
            try
            {
                var userProfile = await _userService.GetUserProfileAsync(id);
                return Ok(userProfile);
            }
            catch (System.Exception ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UserUpdateDto dto)
        {
            try
            {
                var updatedProfile = await _userService.UpdateUserProfileAsync(id, dto);
                return Ok(updatedProfile);
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            try
            {
                var result = await _userService.DeleteUserAsync(id);
                if (result)
                    return Ok(new { Message = "User deleted successfully" });
                else
                    return NotFound(new { Message = "User not found" });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var users = await _userService.GetAllUsersAsync();
                return Ok(users);
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }

        [HttpPost("{id}/profile-picture")]
        public async Task<IActionResult> UploadProfilePicture(int id, IFormFile profilePicture)
        {
            try
            {
                if (profilePicture == null || profilePicture.Length == 0)
                    return BadRequest(new { Message = "No file uploaded" });

                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                var extension = Path.GetExtension(profilePicture.FileName).ToLowerInvariant();
                if (!allowedExtensions.Contains(extension))
                    return BadRequest(new { Message = "Invalid file type. Only image files are allowed." });

                if (profilePicture.Length > 5 * 1024 * 1024)
                    return BadRequest(new { Message = "File size exceeds the 5MB limit" });

                var imageUrl = await _userService.UploadProfilePictureAsync(id, profilePicture);
                return Ok(new { ProfilePictureUrl = imageUrl });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }

        [HttpDelete("{id}/profile-picture")]
        public async Task<IActionResult> DeleteProfilePicture(int id)
        {
            try
            {
                var result = await _userService.DeleteProfilePictureAsync(id);
                if (result)
                    return Ok(new { Message = "Profile picture deleted successfully" });
                else
                    return NotFound(new { Message = "User not found or no profile picture to delete" });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }

        [HttpPost("verify-email")]
        public async Task<IActionResult> VerifyEmail([FromBody] string token)
        {
            try
            {
                var result = await _userService.VerifyUserEmailAsync(token);
                if (result)
                    return Ok(new { Message = "Email verified successfully" });
                else
                    return BadRequest(new { Message = "Invalid verification token" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }

        [HttpPut("{id}/role")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> ChangeUserRole(int id, [FromBody] string role)
        {
            try
            {
                var adminId = GetCurrentUserId();

                var result = await _userService.ChangeUserRoleAsync(adminId, id, role);
                if (result)
                    return Ok(new { Message = "User role updated successfully" });
                else
                    return BadRequest(new { Message = "Failed to update user role" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }
    }
}
