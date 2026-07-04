using SignalRChat.DTOs;

namespace SignalRChat.Services.Interfaces
{
    public interface IPersonService
    {
        Task<IEnumerable<PersonDto>> GetAllAsync();
        Task<PersonDto> GetByIdAsync(Guid id);
        Task AddAsync(PersonDto personDto);
        Task UpdateAsync(PersonDto personDto);
        Task DeleteAsync(Guid id);
    }
}
