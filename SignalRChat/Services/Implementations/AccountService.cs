using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SignalRChat.DTOs;
using SignalRChat.Services.Interfaces;

namespace SignalRChat.Services.Implementations
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;

        public AccountService(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<string> AddUser(string email)
        {
            var existingUser = await _userManager.FindByEmailAsync(email);

            if (existingUser != null)
                return existingUser.Id;

            var username = email.Split('@')[0];

            var user = new IdentityUser
            {
                UserName = username,
                Email = email
            };
            var result = await _userManager.CreateAsync(user, "Salam123!");

            return result.Succeeded ? user.Id : string.Empty;

        }

        public async Task DeleteUserAsync(Guid id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                throw new Exception("User not found");
            }
            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                throw new Exception("Failed to delete user");
            }
        }

        public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
        {
            var users = await _userManager.Users.ToListAsync();
            var userDtos = users.Select(u => new UserDto
            {
                Id = Guid.Parse(u.Id),
                Username = u.UserName,
                Email = u.Email
            }).ToList();
            return userDtos;
        }

        public async Task<UserDto> GetUserByIdAsync(Guid id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                throw new Exception("User not found");
            }
            return new UserDto
            {
                Id = Guid.Parse(user.Id),
                Username = user.UserName,
                Email = user.Email
            };
        }

        public async Task<UserDto> LoginAsync(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);

            if (user == null)
            {
                throw new Exception("User not found");
            }

            var check = await _userManager.CheckPasswordAsync(user, dto.Password);

            if (!check)
            {
                throw new Exception("Password is incorrect");
            }

            var result = await _signInManager.PasswordSignInAsync(
                user.UserName,
                dto.Password,
                dto.RememberMe,
                false);

            if (!result.Succeeded)
            {
                throw new Exception("Login failed");
            }

            return new UserDto
            {
                Id = Guid.Parse(user.Id),
                Username = user.UserName,
                Email = user.Email
            };
        }

        public async Task<UserDto> RegisterAsync(UserDto userDto)
        {
            var user = new IdentityUser
            {
                UserName = userDto.Username,
                Email = userDto.Email
            };
            var result = await _userManager.CreateAsync(user, userDto.Password);
            if (!result.Succeeded)
            {
                throw new Exception("User registration failed");
            }
            return new UserDto
            {
                Id = Guid.Parse(user.Id),
                Username = user.UserName,
                Email = user.Email
            };
        }

        public async Task UpdateUserAsync(UserDto userDto)
        {
            var user = await _userManager.FindByIdAsync(userDto.Id.ToString());
            if (user == null)
            {
                throw new Exception("User not found");
            }
            user.UserName = userDto.Username;
            user.Email = userDto.Email;
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                throw new Exception("Failed to update user");
            }
        }
    }
}
