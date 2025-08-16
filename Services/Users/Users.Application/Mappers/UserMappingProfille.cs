

using AutoMapper;
using Users.Application.Commands;
using Users.Application.Responses;
using Users.Core.Entities;

namespace Users.Application.Mappers
{
    public class UserMappingProfille : Profile
    {
        public UserMappingProfille()
        {
            CreateMap<User, UserResponse>().ReverseMap();
            CreateMap<User, UpdateUserCommand>().ReverseMap();
            CreateMap<CreateUserCommand, User>().ReverseMap();
        }
    }
}
