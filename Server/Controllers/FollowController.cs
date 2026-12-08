using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Server.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class FollowController : ControllerBase
    {
        private readonly IFollowService _followService;

        public FollowController(IFollowService followService)
        {
            _followService = followService;
        }

        // ✅ Helper method to get current user ID from claims
        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdClaim, out var userId) ? userId : 0;
        }

        [HttpPost("{followedId}")]
        public async Task<IActionResult> FollowUser(int followedId)
        {
            var followerId = GetCurrentUserId();

            var result = await _followService.FollowUserAsync(followerId, followedId);

            return result switch
            {
                FollowResult.Success => Ok(new { message = "Successfully followed user" }),
                FollowResult.AlreadyFollowing => BadRequest(new { message = "You are already following this user" }),
                FollowResult.UserNotFound => NotFound(new { message = "User not found" }),
                FollowResult.SelfFollowNotAllowed => BadRequest(new { message = "You cannot follow yourself" }),
                _ => StatusCode(500, new { message = "An error occurred while processing your request" })
            };
        }

        [HttpDelete("{followedId}")]
        public async Task<IActionResult> UnfollowUser(int followedId)
        {
            var followerId = GetCurrentUserId();

            var success = await _followService.UnfollowUserAsync(followerId, followedId);

            if (!success)
                return NotFound(new { message = "No follow relationship found" });

            return Ok(new { message = "Successfully unfollowed user" });
        }

        [HttpGet("followers/{userId}")]
        public async Task<IActionResult> GetFollowers(int userId)
        {
            var followers = await _followService.GetUserFollowersAsync(userId);
            return Ok(followers);
        }

        [HttpGet("following/{userId}")]
        public async Task<IActionResult> GetFollowing(int userId)
        {
            var following = await _followService.GetUserFollowingAsync(userId);
            return Ok(following);
        }

        [HttpGet("followers/count/{userId}")]
        public async Task<IActionResult> GetFollowerCount(int userId)
        {
            var count = await _followService.GetFollowerCountAsync(userId);
            return Ok(new { count });
        }

        [HttpGet("following/count/{userId}")]
        public async Task<IActionResult> GetFollowingCount(int userId)
        {
            var count = await _followService.GetFollowingCountAsync(userId);
            return Ok(new { count });
        }

        [HttpGet("is-following/{followedId}")]
        public async Task<IActionResult> IsFollowing(int followedId)
        {
            var followerId = GetCurrentUserId();
            var isFollowing = await _followService.IsFollowingAsync(followerId, followedId);
            return Ok(new { isFollowing });
        }
    }
}
