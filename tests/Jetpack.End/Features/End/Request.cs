using FluentResults;
using Mediator;

namespace Jetpack.End.Features.End;

public class Request : IRequest<Result<Response>>
{
    public string? Error { get; set; } = null!;
}
