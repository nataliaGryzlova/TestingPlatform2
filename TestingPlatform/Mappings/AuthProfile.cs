using AutoMapper;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Requests.Auth;
using TestingPlatform.Responses.Auth;

namespace TestingPlatform.Mappings;

public class AuthProfile : Profile
{
    public AuthProfile()
    {
        CreateMap<AuthRequest, UserLoginDto>();
        CreateMap<UserDto, AuthResponse>();
    }
}