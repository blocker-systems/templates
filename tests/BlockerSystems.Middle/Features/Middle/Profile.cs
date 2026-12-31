using BlockerSystems.Middle.Services.Models;

namespace BlockerSystems.Middle.Features.Middle;

public class Profile : AutoMapper.Profile
{
    public Profile()
    {
        CreateMap<IMiddle, Response>();
    }
}
