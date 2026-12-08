using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class FollowService : IFollowService
    {
        private readonly IFollowRepository _followRepository;
        private readonly IUserRepository _userRepository;
        private readonly INotificationService _notificationService;
        private readonly ILogger<FollowService> _logger;

        public FollowService(
            IFollowRepository followRepository,
            IUserRepository userRepository,
            INotificationService notificationService,
            ILogger<FollowService> logger)
        {
            _followRepository = followRepository;
            _userRepository = userRepository;
            _notificationService = notificationService;
            _logger = logger;
        }

        public async Task<FollowResult> FollowUserAsync(int followerId, int followedId)
        {
            try
            {
                // Validate users exist
                var follower = await _userRepository.GetUserByIdAsync(followerId);
                var followed = await _userRepository.GetUserByIdAsync(followedId);

                if (follower == null || followed == null)
                {
                    _logger.LogWarning($"Follow attempt with non-existent users. Follower: {followerId}, Followed: {followedId}");
                    return FollowResult.UserNotFound;
                }

                // Prevent self-follow
                if (followerId == followedId)
                {
                    _logger.LogWarning($"User {followerId} attempted to follow themselves");
                    return FollowResult.SelfFollowNotAllowed;
                }

                // Check if already following
                if (await _followRepository.CheckFollowExistsAsync(followerId, followedId))
                {
                    _logger.LogInformation($"User {followerId} is already following {followedId}");
                    return FollowResult.AlreadyFollowing;
                }

                // Create follow relationship
                await _followRepository.FollowUserAsync(followerId, followedId);
                _logger.LogInformation($"User {followerId} successfully followed {followedId}");

                // Send notification
                await SendNewFollowerNotification(follower, followed);

                return FollowResult.Success;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error following user {followedId} by {followerId}");
                return FollowResult.Error;
            }
        }

        public async Task<bool> UnfollowUserAsync(int followerId, int followedId)
        {
            try
            {
                var result = await _followRepository.UnfollowUserAsync(followerId, followedId);
                if (result)
                {
                    _logger.LogInformation($"User {followerId} unfollowed {followedId}");
                }
                else
                {
                    _logger.LogInformation($"No follow relationship found between {followerId} and {followedId}");
                }
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error unfollowing user {followedId} by {followerId}");
                return false;
            }
        }

        public async Task<List<User>> GetUserFollowersAsync(int userId)
        {
            try
            {
                return await _followRepository.GetFollowersAsync(userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving followers for user {userId}");
                return new List<User>();
            }
        }

        public async Task<List<User>> GetUserFollowingAsync(int userId)
        {
            try
            {
                return await _followRepository.GetFollowingAsync(userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving who user {userId} is following");
                return new List<User>();
            }
        }

        public async Task<int> GetFollowerCountAsync(int userId)
        {
            try
            {
                return await _followRepository.GetFollowerCountAsync(userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting follower count for user {userId}");
                return 0;
            }
        }

        public async Task<int> GetFollowingCountAsync(int userId)
        {
            try
            {
                return await _followRepository.GetFollowingCountAsync(userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting following count for user {userId}");
                return 0;
            }
        }

        public async Task<bool> IsFollowingAsync(int followerId, int followedId)
        {
            try
            {
                return await _followRepository.CheckFollowExistsAsync(followerId, followedId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error checking follow status between {followerId} and {followedId}");
                return false;
            }
        }

        private async Task SendNewFollowerNotification(User follower, User followed)
        {
            try
            {
                string message = $"{follower.FullName} started following you";
                await _notificationService.CreateNotificationAsync(
                    followed.Id,
                    message,
                    "Follow"); 

                _logger.LogInformation($"Sent follow notification to user {followed.Id}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to send follow notification to user {followed.Id}");
            }
        }
    }
}
