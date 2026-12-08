using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
namespace Domain.Interfaces
{
    public interface IFavoriteRepository
    {
        Task AddFavoriteAsync(int userId, int listingId);
        Task RemoveFavoriteAsync(int userId, int listingId);
        Task<List<Favorite>> GetUserFavoritesAsync(int userId);
        Task<bool> CheckFavoriteExistsAsync(int userId, int listingId);
    }

}
