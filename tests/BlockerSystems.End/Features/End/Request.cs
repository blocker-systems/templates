using FluentResults;
using Mediator;

namespace BlockerSystems.End.Features.End;

public class Request : IRequest<Result<Response>>
{
    public string? Error { get; set; } = null!;
}
