using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly MartContext _context;

        public UserRepository(MartContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<User> GetUserByIdAsync(int id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task<User> GetUserByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task AddUserAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateUserAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteUserAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<User> GetUserWithDetailsAsync(int id)
        {
            return await _context.Users
                .Include(u => u.Listings)
                .Include(u => u.Cart)
                .Include(u => u.Favorites)
                .Include(u => u.Followers)
                .Include(u => u.Following)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Users.AnyAsync(u => u.Email == email);
        }

        public async Task<IEnumerable<User>> GetUsersByRoleAsync(string role)
        {
            return await _context.Users
                .Where(u => u.Role == role)
                .ToListAsync();
        }

        public async Task<IEnumerable<Listing>> GetUserListingsAsync(int userId)
        {
            return await _context.Listings
                .Where(l => l.UserId == userId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Favorite>> GetUserFavoritesAsync(int userId)
        {
            return await _context.Favorites
                .Include(f => f.Listing)
                .Where(f => f.UserId == userId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Follow>> GetUserFollowersAsync(int userId)
        {
            return await _context.Follows
                .Include(f => f.Follower)
                .Where(f => f.FollowedId == userId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Follow>> GetUserFollowingAsync(int userId)
        {
            return await _context.Follows
                .Include(f => f.Followed)
                .Where(f => f.FollowerId == userId)
                .ToListAsync();
        }

        public async Task<Cart> GetUserCartWithItemsAsync(int userId)
        {
            return await _context.Carts
                .Include(c => c.Items)
                .ThenInclude(ci => ci.Listing)
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }

        public async Task<User> VerifyUserCredentialsAsync(string email, string passwordHash)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email && u.Password == passwordHash);
        }

        public async Task UpdateUserVerificationStatusAsync(int userId, bool isVerified)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user != null)
            {
                user.IsVerified = isVerified;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<User>> SearchUsersByNameAsync(string name)
        {
            return await _context.Users
                .Where(u => u.FullName.Contains(name))
                .ToListAsync();
        }
    }
}
