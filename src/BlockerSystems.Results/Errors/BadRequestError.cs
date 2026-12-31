using BlockerSystems.Results.Common;
using Microsoft.AspNetCore.Http;

namespace BlockerSystems.Results.Errors;

public sealed class BadRequestError : ProblemError
{
    public BadRequestError() : this("Bad Request")
    {
    }

    public BadRequestError(string message)
    {
        Status = StatusCodes.Status400BadRequest;
        Detail = message;

        var errors = new List<ProblemErrorDetail>
        {
            new ProblemErrorDetail
            {
                Code = "400",
                Title = "Bad Request",
                Detail = message
            }
        };

        Metadata["errors"] =  errors;
    }

    public BadRequestError(string message, List<ProblemErrorDetail> errors) : this(message)
    {
        if (errors.Count == 0)
            return;

        Metadata["errors"] =  errors;

    }
}
