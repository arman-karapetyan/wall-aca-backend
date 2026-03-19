using AutoMapper;
using wall_aca_backend.Dtos.Auth;
using wall_aca_backend.Entities;
using wall_aca_backend.Utilities;

namespace wall_aca_backend.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<User, UserDto>()
            .ForMember(d => d.Role, o => o.MapFrom(s => s.RoleFlags.GetRoleFlags().GetPrimaryRoleName()));
    }
}