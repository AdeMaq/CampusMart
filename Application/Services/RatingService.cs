using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services
{
    public class RatingService : IRatingService
    {
        private readonly IRatingRepository _ratingRepo;
        //private readonly INotificationService _notificationService; // Optional

        public RatingService(IRatingRepository ratingRepo)// INotificationService notificationService)
        {
            _ratingRepo = ratingRepo;
           // _notificationService = notificationService;
        }

        public async Task RateUserAsync(int raterId, int rateeId, RatingDto dto)
        {
            var rating = new Rating
            {
                RaterId = raterId,
                RateeId = rateeId,
                Score = dto.Score,
                Comment = dto.Comment,
                RatedAt = DateTime.UtcNow
            };

            await _ratingRepo.AddRatingAsync(rating);
            await NotifyNewRatingAsync(raterId, rateeId);
        }

        public async Task UpdateRatingAsync(int ratingId, RatingDto dto)
        {
            var rating = await _ratingRepo.GetRatingByIdAsync(ratingId);
            if (rating != null)
            {
                rating.Score = dto.Score;
                rating.Comment = dto.Comment;
                await _ratingRepo.UpdateRatingAsync(rating);
            }
        }

        public async Task<List<Rating>> GetUserRatingsAsync(int userId)
        {
            return await _ratingRepo.GetRatingsByUserIdAsync(userId);
        }

        public async Task DeleteRatingAsync(int id)
        {
            var rating = await _ratingRepo.GetRatingByIdAsync(id);
            if (rating == null)
                throw new Exception("Rating not found");

            await _ratingRepo.DeleteRatingAsync(id);
        }


        public async Task NotifyNewRatingAsync(int raterId, int rateeId)
        {
            // Example notification logic
            // await _notificationService.SendAsync($"User {raterId} rated User {rateeId}.");
        }
    }

}
