using FluentResults;
using Mediator;

namespace BlockerSystems.Middle.Features.Default;

public class Handler : IRequestHandler<Request, Result<Unit>>
{
    public Handler()
    {

    }

    public async ValueTask<Result<Unit>> Handle(Request request, CancellationToken cancellationToken)
    {
        return Unit.Value;
    }
}
