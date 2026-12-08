using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services
{
    public class FavoriteService : IFavoriteService
    {
        private readonly IFavoriteRepository _favoriteRepository;
        //private readonly INotificationService _notificationService; // Optional if you implement notification logic

        public FavoriteService(IFavoriteRepository favoriteRepository) //INotificationService notificationService)
        {
            _favoriteRepository = favoriteRepository;
           // _notificationService = notificationService;
        }

        public async Task ToggleFavoriteAsync(int userId, int listingId)
        {
            var exists = await _favoriteRepository.CheckFavoriteExistsAsync(userId, listingId);

            if (exists)
            {
                await _favoriteRepository.RemoveFavoriteAsync(userId, listingId);
            }
            else
            {
                await _favoriteRepository.AddFavoriteAsync(userId, listingId);
                await NotifyFavoriteActivityAsync(userId, listingId);
            }
        }

        public async Task<List<Listing>> GetUserFavoritesAsync(int userId)
        {
            var favorites = await _favoriteRepository.GetUserFavoritesAsync(userId);
            return favorites.Select(f => f.Listing).ToList();
        }

        public async Task NotifyFavoriteActivityAsync(int userId, int listingId)
        {
            // Example: notify the seller that their listing was favorited
            var message = $"User {userId} favorited your listing {listingId}";
            // await _notificationService.SendNotificationAsync(message);
            Console.WriteLine($"User {userId} favorited listing {listingId}");

        }
    }


}
