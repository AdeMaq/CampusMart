using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces;
using Domain.Entities;

namespace Application.Services
{
    public interface IRatingService
    {
        Task RateUserAsync(int raterId, int rateeId, RatingDto dto);
        Task UpdateRatingAsync(int ratingId, RatingDto dto);
        Task<List<Rating>> GetUserRatingsAsync(int userId);
        Task NotifyNewRatingAsync(int raterId, int rateeId);
        Task DeleteRatingAsync(int id);
    }

}
