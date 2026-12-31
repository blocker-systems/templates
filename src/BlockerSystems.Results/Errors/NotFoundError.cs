using BlockerSystems.Results.Common;
using Microsoft.AspNetCore.Http;

namespace BlockerSystems.Results.Errors;

public sealed class NotFoundError : ProblemError
{
    public NotFoundError() : this("Not Found")
    {
    }

    public NotFoundError(string message)
    {
        Status = StatusCodes.Status404NotFound;
        Detail = message;

        var errors = new List<ProblemErrorDetail>
        {
            new ProblemErrorDetail
            {
                Code = "404",
                Title = "Not Found",
                Detail = message
            }
        };

        Metadata["errors"] =  errors;
    }

    public NotFoundError(string message, List<ProblemErrorDetail> errors)
    {
        if (errors.Count == 0)
            return;

        Metadata["errors"] =  errors;
    }
}
