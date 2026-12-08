using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class FollowRepository : IFollowRepository
    {
        private readonly MartContext _context;

        public FollowRepository(MartContext context)
        {
            _context = context;
        }

        public async Task<Follow> FollowUserAsync(int followerId, int followedId)
        {
            var existingFollow = await _context.Follows
                .FirstOrDefaultAsync(f => f.FollowerId == followerId && f.FollowedId == followedId);

            if (existingFollow != null)
            {
                return existingFollow;
            }

            var followerExists = await _context.Users.AnyAsync(u => u.Id == followerId);
            var followedExists = await _context.Users.AnyAsync(u => u.Id == followedId);

            if (!followerExists || !followedExists)
            {
                throw new ArgumentException("One or both users do not exist");
            }

            if (followerId == followedId)
            {
                throw new InvalidOperationException("Users cannot follow themselves");
            }

            var follow = new Follow
            {
                FollowerId = followerId,
                FollowedId = followedId,
                FollowedAt = DateTime.UtcNow
            };

            _context.Follows.Add(follow);
            await _context.SaveChangesAsync();

            return follow;
        }

        public async Task<bool> UnfollowUserAsync(int followerId, int followedId)
        {
            var follow = await _context.Follows
                .FirstOrDefaultAsync(f => f.FollowerId == followerId && f.FollowedId == followedId);

            if (follow == null)
            {
                return false;
            }

            _context.Follows.Remove(follow);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<User>> GetFollowersAsync(int userId)
        {
            return await _context.Follows
                .Where(f => f.FollowedId == userId)
                .Include(f => f.Follower)
                .Select(f => f.Follower)
                .ToListAsync();
        }

        public async Task<List<User>> GetFollowingAsync(int userId)
        {
            return await _context.Follows
                .Where(f => f.FollowerId == userId)
                .Include(f => f.Followed)
                .Select(f => f.Followed)
                .ToListAsync();
        }

        public async Task<bool> CheckFollowExistsAsync(int followerId, int followedId)
        {
            return await _context.Follows
                .AnyAsync(f => f.FollowerId == followerId && f.FollowedId == followedId);
        }

        public async Task<int> GetFollowerCountAsync(int userId)
        {
            return await _context.Follows
                .CountAsync(f => f.FollowedId == userId);
        }

        public async Task<int> GetFollowingCountAsync(int userId)
        {
            return await _context.Follows
                .CountAsync(f => f.FollowerId == userId);
        }
    }
}
