using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IFollowService
    {
        Task<FollowResult> FollowUserAsync(int followerId, int followedId);
        Task<bool> UnfollowUserAsync(int followerId, int followedId);
        Task<List<User>> GetUserFollowersAsync(int userId);
        Task<List<User>> GetUserFollowingAsync(int userId);
        Task<int> GetFollowerCountAsync(int userId);
        Task<int> GetFollowingCountAsync(int userId);
        Task<bool> IsFollowingAsync(int followerId, int followedId);
    }

    public enum FollowResult
    {
        Success,
        AlreadyFollowing,
        UserNotFound,
        SelfFollowNotAllowed,
        Error
    }
}
