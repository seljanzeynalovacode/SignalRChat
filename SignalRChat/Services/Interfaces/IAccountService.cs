using SignalRChat.DTOs;

namespace SignalRChat.Services.Interfaces
{
    public interface IAccountService
    {
        Task<UserDto> RegisterAsync(UserDto userDto);
        Task<string> AddUser(string email);
        Task<UserDto> LoginAsync(LoginDto dto);
        Task<UserDto> GetUserByIdAsync(Guid id);
        Task<IEnumerable<UserDto>> GetAllUsersAsync();
        Task UpdateUserAsync(UserDto userDto);
        Task DeleteUserAsync(Guid id);
    }
}
