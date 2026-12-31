using FluentResults;
using Mediator;

namespace BlockerSystems.Middle.Features.Middle;

public class Request : IRequest<Result<Response>>
{
    public string? Error { get; set; } = null!;
}
