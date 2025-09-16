using AutoMapper;
using Paxera.Application.DTOs;
using Paxera.Core.Entities;

namespace Paxera.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Customer mappings
        CreateMap<Customer, CustomerDto>()
            .ForMember(dest => dest.Plan, opt => opt.MapFrom(src => src.Plan));

        // Plan mappings
        CreateMap<Plan, PlanDto>()
            .ForMember(dest => dest.IsExpired, opt => opt.MapFrom(src => src.IsExpired))
            .ForMember(dest => dest.InGracePeriod, opt => opt.MapFrom(src => src.IsInGracePeriod))
            .ForMember(dest => dest.RemainingCount, opt => opt.MapFrom(src => src.RemainingCount))
            .ForMember(dest => dest.RemainingGraceCount, opt => opt.MapFrom(src => src.RemainingGraceCount))
            .ForMember(dest => dest.IsOverused, opt => opt.MapFrom(src => src.IsOverused));

        // Plan status mappings
        CreateMap<Plan, PlanStatusResponse>()
            .ForMember(dest => dest.IsExpired, opt => opt.MapFrom(src => src.IsExpired))
            .ForMember(dest => dest.InGracePeriod, opt => opt.MapFrom(src => src.IsInGracePeriod))
            .ForMember(dest => dest.Remaining, opt => opt.MapFrom(src => src.RemainingCount))
            .ForMember(dest => dest.GraceRemaining, opt => opt.MapFrom(src => src.RemainingGraceCount))
            .ForMember(dest => dest.IsOverused, opt => opt.MapFrom(src => src.IsOverused));

        // Usage result mappings
        CreateMap<UsageResult, UsageReportResponse>()
            .ForMember(dest => dest.Remaining, opt => opt.MapFrom(src => src.RemainingCount))
            .ForMember(dest => dest.GraceRemaining, opt => opt.MapFrom(src => src.RemainingGraceCount));
    }
}
