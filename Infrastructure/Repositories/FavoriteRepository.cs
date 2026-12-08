using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
public class FavoriteRepository : IFavoriteRepository
{
    private readonly MartContext _context;

    public FavoriteRepository(MartContext context)
    {
        _context = context;
    }

    public async Task AddFavoriteAsync(int userId, int listingId)
    {
        if (!await CheckFavoriteExistsAsync(userId, listingId))
        {
            var favorite = new Favorite
            {
                UserId = userId,
                ListingId = listingId
            };

            _context.Favorites.Add(favorite);
            await _context.SaveChangesAsync();
        }
    }

    public async Task RemoveFavoriteAsync(int userId, int listingId)
    {
        var favorite = await _context.Favorites
            .FirstOrDefaultAsync(f => f.UserId == userId && f.ListingId == listingId);

        if (favorite != null)
        {
            _context.Favorites.Remove(favorite);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<Favorite>> GetUserFavoritesAsync(int userId)
    {
        return await _context.Favorites
            .Include(f => f.Listing)
            .Where(f => f.UserId == userId)
            .ToListAsync();
    }

    public async Task<bool> CheckFavoriteExistsAsync(int userId, int listingId)
    {
        return await _context.Favorites
            .AnyAsync(f => f.UserId == userId && f.ListingId == listingId);
    }
}