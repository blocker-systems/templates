using Jetpack.Middle.Services.Models;

namespace Jetpack.Middle.Features.Middle;

public class Profile : AutoMapper.Profile
{
    public Profile()
    {
        CreateMap<IMiddle, Response>();
    }
}
