using Domain.Entities;
using Microsoft.AspNetCore.Http;
using System.IO;
using Application.DTOs;


namespace Application.Interfaces
{
    public interface IUserService
    {
        Task<User> RegisterUserAsync(UserRegistrationDto dto);
        Task<User> LoginUserAsync(UserLoginDto dto);
        Task<UserProfileDto> GetUserProfileAsync(int userId);
        Task<UserProfileDto> UpdateUserProfileAsync(int userId, UserUpdateDto dto);
        Task<IEnumerable<UserProfileDto>> GetAllUsersAsync();
        Task<bool> DeleteUserAsync(int userId);
        Task<string> UploadProfilePictureAsync(int userId, IFormFile file);
        Task<bool> DeleteProfilePictureAsync(int userId);

        Task<bool> VerifyUserEmailAsync(string token);
        Task<bool> ChangeUserRoleAsync(int adminId, int targetUserId, string role);
        Task<User> VerifyUserCredentialsAsync(string email, string password);
    }
}
