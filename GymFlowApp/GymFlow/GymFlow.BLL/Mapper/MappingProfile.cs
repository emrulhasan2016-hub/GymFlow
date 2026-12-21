using AutoMapper;
using GymFlow.BLL.DTOs;
using GymFlow.DAL.Model;

namespace GymFlow.BLL.Mapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<User, UserDto>();

            CreateMap<Membership, MembershipDto>()
                .ForMember(d => d.DaysRemaining, o => o.MapFrom(s =>
                    s.EndDate > DateTime.UtcNow
                        ? (int)Math.Ceiling((s.EndDate - DateTime.UtcNow).TotalDays)
                        : 0));
        }
    }
}
