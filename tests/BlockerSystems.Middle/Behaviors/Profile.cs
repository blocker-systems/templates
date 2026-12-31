using FluentValidation.Results;
using BlockerSystems.Results.Common;

namespace BlockerSystems.Middle.Behaviors;

public class Profile : AutoMapper.Profile
{
    public Profile()
    {
        CreateMap<ValidationFailure, ProblemErrorDetail>()
            .ForMember(dest => dest.Code, opt => opt.MapFrom(src => src.ErrorCode))
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.PropertyName))
            .ForMember(dest => dest.Detail, opt => opt.MapFrom(src => src.ErrorMessage));
    }
}
