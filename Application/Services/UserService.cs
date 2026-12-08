using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Application.DTOs;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.IO;
using Microsoft.AspNetCore.Authorization;


namespace Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User> RegisterUserAsync(UserRegistrationDto dto)
        {
            if (await _userRepository.EmailExistsAsync(dto.Email))
            {
                throw new ApplicationException("Email already registered");
            }

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                Password = dto.Password, 
                IsVerified = false,
                Role = "User"
            };

            await _userRepository.AddUserAsync(user);
            return user;
        }

        public async Task<User> LoginUserAsync(UserLoginDto dto)
        {
            var user = await _userRepository.VerifyUserCredentialsAsync(dto.Email, dto.Password);
            if (user == null)
            {
                throw new ApplicationException("Invalid email or password");
            }

            if (!user.IsVerified)
            {
                throw new ApplicationException("Account not verified");
            }

            return user;
        }

        public async Task<UserProfileDto> GetUserProfileAsync(int userId)
        {
            var user = await _userRepository.GetUserWithDetailsAsync(userId);
            if (user == null)
            {
                throw new KeyNotFoundException("User not found");
            }

            return new UserProfileDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                ProfilePictureUrl = user.ProfilePictureUrl,
                ListingsCount = user.Listings?.Count ?? 0,
                FollowersCount = user.Followers?.Count ?? 0,
                FollowingCount = user.Following?.Count ?? 0
            };
        }

        public async Task<UserProfileDto> UpdateUserProfileAsync(int userId, UserUpdateDto dto)
        {
            var user = await _userRepository.GetUserByIdAsync(userId);
            if (user == null)
            {
                throw new KeyNotFoundException("User not found");
            }

            user.FullName = dto.FullName ?? user.FullName;
            user.ProfilePictureUrl = dto.ProfilePictureUrl ?? user.ProfilePictureUrl;

            await _userRepository.UpdateUserAsync(user);

            return await GetUserProfileAsync(userId);
        }

        public async Task<IEnumerable<UserProfileDto>> GetAllUsersAsync()
        {
            var users = await _userRepository.GetAllUsersAsync();
            var userDtos = new List<UserProfileDto>();

            foreach (var user in users)
            {
                userDtos.Add(new UserProfileDto
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email,
                    ProfilePictureUrl = user.ProfilePictureUrl
                });
            }

            return userDtos;
        }

        public async Task<bool> DeleteUserAsync(int userId)
        {
            var user = await _userRepository.GetUserByIdAsync(userId);
            if (user == null)
            {
                return false;
            }

            await _userRepository.DeleteUserAsync(userId);
            return true;
        }

        public async Task<string> UploadProfilePictureAsync(int userId, IFormFile profilePicture)
        {
            var user = await _userRepository.GetUserByIdAsync(userId);
            if (user == null)
                throw new Exception("User not found");

            if (profilePicture != null && profilePicture.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(profilePicture.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", fileName);
                var imageDirectory = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");

                if (!Directory.Exists(imageDirectory))
                {
                    Directory.CreateDirectory(imageDirectory);
                }
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await profilePicture.CopyToAsync(stream);
                }
                user.ProfilePictureUrl = "/images/" + fileName;
                await _userRepository.UpdateUserAsync(user);

                return user.ProfilePictureUrl;
            }
            else
            {
                throw new Exception("No file uploaded or file is empty");
            }
        }

        public async Task<bool> DeleteProfilePictureAsync(int userId)
        {
            var user = await _userRepository.GetUserByIdAsync(userId);
            if (user == null || string.IsNullOrEmpty(user.ProfilePictureUrl))
                return false;

            var fileName = Path.GetFileName(user.ProfilePictureUrl);
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", fileName);

            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }

            user.ProfilePictureUrl = null;
            await _userRepository.UpdateUserAsync(user);

            return true;
        }

        public async Task<bool> VerifyUserEmailAsync(string token)
        {

            var user = await _userRepository.GetUserByEmailAsync(token);
            if (user == null) return false;

            user.IsVerified = true;
            await _userRepository.UpdateUserAsync(user);
            return true;
        }

        [Authorize(Policy = "AdminOnly")]
        public async Task<bool> ChangeUserRoleAsync(int adminId, int targetUserId, string role)
        {
            var admin = await _userRepository.GetUserByIdAsync(adminId);
            if (admin == null || admin.Role != "Admin") return false;

            var targetUser = await _userRepository.GetUserByIdAsync(targetUserId);
            if (targetUser == null) return false;

            targetUser.Role = role;
            await _userRepository.UpdateUserAsync(targetUser);
            return true;
        }

        public async Task<User> VerifyUserCredentialsAsync(string email, string password)
        {
            return await _userRepository.VerifyUserCredentialsAsync(email, password);
        }
    }
}
