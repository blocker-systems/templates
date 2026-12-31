using FluentResults;
using Mediator;

namespace BlockerSystems.Middle.Features.Default;

public class Request : IRequest<Result<Unit>>
{
    public string IsValid { get; set; } = null!;
}
