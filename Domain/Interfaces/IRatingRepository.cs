using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
namespace Domain.Interfaces
{
    public interface IRatingRepository
    {
        Task AddRatingAsync(Rating rating);
        Task UpdateRatingAsync(Rating rating);
        Task<List<Rating>> GetRatingsByUserIdAsync(int userId);
        Task<Rating> GetRatingByIdAsync(int id);
        Task DeleteRatingAsync(int id);
    }
}
