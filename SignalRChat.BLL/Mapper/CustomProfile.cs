using AutoMapper;
using SignalRChat.DTOs;
using SignalRChat.Entities;

namespace SignalRChat.Mapper
{
    public class CustomProfile : Profile
    {
        public CustomProfile()
        {
            CreateMap<Person, PersonDto>().ReverseMap();
        }
    }
}
