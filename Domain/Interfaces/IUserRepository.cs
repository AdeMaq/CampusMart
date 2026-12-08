using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<User> GetUserByIdAsync(int id);
        Task<User> GetUserByEmailAsync(string email);
        Task AddUserAsync(User user);
        Task UpdateUserAsync(User user);
        Task DeleteUserAsync(int id);
        Task<User> GetUserWithDetailsAsync(int id);
        Task<bool> EmailExistsAsync(string email);
        Task<IEnumerable<User>> GetUsersByRoleAsync(string role);
        Task<IEnumerable<Listing>> GetUserListingsAsync(int userId);
        Task<IEnumerable<Favorite>> GetUserFavoritesAsync(int userId);
        Task<IEnumerable<Follow>> GetUserFollowersAsync(int userId);
        Task<IEnumerable<Follow>> GetUserFollowingAsync(int userId);
        Task<Cart> GetUserCartWithItemsAsync(int userId);
        Task<User> VerifyUserCredentialsAsync(string email, string passwordHash);
        Task UpdateUserVerificationStatusAsync(int userId, bool isVerified);
        Task<IEnumerable<User>> SearchUsersByNameAsync(string name);
    }
}
