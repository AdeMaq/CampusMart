using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
namespace Application.Interfaces
{
    public interface IFavoriteService
    {
        Task ToggleFavoriteAsync(int userId, int listingId);
        Task<List<Listing>> GetUserFavoritesAsync(int userId);
        Task NotifyFavoriteActivityAsync(int userId, int listingId);
    }

}
