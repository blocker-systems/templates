using FluentResults;
using Mediator;

namespace Jetpack.Middle.Features.Middle;

public class Request : IRequest<Result<Response>>
{
    public string? Error { get; set; } = null!;
}
