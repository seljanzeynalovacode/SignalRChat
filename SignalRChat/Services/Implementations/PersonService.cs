using AutoMapper;
using Microsoft.AspNetCore.Identity;
using SignalRChat.DTOs;
using SignalRChat.Entities;
using SignalRChat.Repository;
using SignalRChat.Services.Interfaces;

namespace SignalRChat.Services.Implementations
{
    public class PersonService : IPersonService
    {
        private readonly IGenericRepository<Person> _repository;
        private readonly IMapper _mapper;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IAccountService _accountService;

        public PersonService(IGenericRepository<Person> personRepository, IMapper mapper, IAccountService accountService, UserManager<IdentityUser> userManager)
        {
            _repository = personRepository;
            _mapper = mapper;
            _accountService = accountService;
            _userManager = userManager;
        }

        public async Task AddAsync(PersonDto personDto)
        {
            var entity = _mapper.Map<Person>(personDto);
            var userId = await _accountService.AddUser(personDto.Email);
            entity.UserId = userId;
            await _repository.AddAsync(entity);
        }

        public async Task DeleteAsync(Guid id)
        {
            var person = await _repository.GetByIdAsync(id);
            if (person == null)
            {
                throw new Exception("Person not found");
            }
            var dbuser = await _userManager.FindByIdAsync(person.UserId);
            if (dbuser != null)
            {
                var result = await _userManager.DeleteAsync(dbuser);
                if (!result.Succeeded)
                {
                    throw new Exception("Failed to delete user");
                }
            }
            await _repository.DeleteAsync(id);
        }

        public async Task<IEnumerable<PersonDto>> GetAllAsync()
        {
            var persons = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<PersonDto>>(persons);
        }

        public async Task<PersonDto> GetByIdAsync(Guid id)
        {
            var person = await _repository.GetByIdAsync(id);
            if (person == null)
            {
                throw new Exception("Person not found");
            }
            
            return _mapper.Map<PersonDto>(person);
        }

        public async Task UpdateAsync(PersonDto personDto)
        {
            var entity = await _repository.GetByIdAsync(personDto.Id);
            var userId = await _userManager.FindByEmailAsync(personDto.Email);
            if (entity == null)
            {
                throw new Exception("Person not found");
            }

            _mapper.Map(personDto, entity);
            entity.UserId = userId?.Id; // Update the UserId if the email has changed
            await _repository.UpdateAsync(entity);
        }
    }
}
