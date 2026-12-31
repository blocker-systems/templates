using FluentResults;
using BlockerSystems.Results.Errors;
using Mediator;

namespace BlockerSystems.End.Features.End;

public class Handler : IRequestHandler<Request, Result<Response>>
{

    public async ValueTask<Result<Response>> Handle(Request request, CancellationToken cancellationToken)
    {
        await Task.Delay(TimeSpan.FromSeconds(1), cancellationToken);

        if (request.Error is not null)
        {
            Error error = request.Error switch
            {
                "BadRequest" => new BadRequestError("Something Went Wrong", Errors.BadRequestErrors),
                "NotFound" => new NotFoundError("I looked everywhere but its not here.", Errors.NotFoundErrors),
                "InternalServer" => new InternalServerError("It will be a long day today.", Errors.InternalServerErrors),
                "Exception" => new ExceptionError(new Exception("Exception Message")),
                _ => throw new NotImplementedException()
            };

            error.CausedBy(new BadRequestError("Bad Request", Errors.BadRequestErrors));
            return Result.Fail(error);
        }

        return new Response();;
    }
}
