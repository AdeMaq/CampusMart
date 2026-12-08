using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Application.Interfaces; // Adjust namespace
using Microsoft.AspNetCore.Authorization;
using Application.Interfaces.ServicesInterfaces;

[ApiController]
[Route("api/[controller]")]
public class FavoritesController : ControllerBase
{
    private readonly IFavoriteService _favoriteService;

    public FavoritesController(IFavoriteService favoriteService)
    {
        _favoriteService = favoriteService;
    }

    // POST: /api/favorites/toggle/{listingId}
    [HttpPost("toggle/{listingId}")]
    [Authorize] // Ensure user is authenticated
    public async Task<IActionResult> ToggleFavorite(int listingId)
    {
        // Get userId from authenticated user (or you can pass it explicitly)
        var userIdString = User.Claims.FirstOrDefault(c => c.Type == "UserId")?.Value;
        if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int userId))
        {
            return Unauthorized("User ID not found in token.");
        }

        await _favoriteService.ToggleFavoriteAsync(userId, listingId);
        return Ok(new { message = "Favorite status toggled." });
    }

    // GET: /api/favorites
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetFavorites()
    {
        var userIdString = User.Claims.FirstOrDefault(c => c.Type == "UserId")?.Value;
        if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int userId))
        {
            return Unauthorized("User ID not found in token.");
        }

        var favorites = await _favoriteService.GetUserFavoritesAsync(userId);
        return Ok(favorites);
    }
}
