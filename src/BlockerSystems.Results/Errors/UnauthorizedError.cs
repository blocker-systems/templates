using BlockerSystems.Results.Common;
using Microsoft.AspNetCore.Http;

namespace BlockerSystems.Results.Errors;

public sealed class UnauthorizedError : ProblemError
{
    public UnauthorizedError() : this("Unauthorized")
    {
    }

    public UnauthorizedError(string message)
    {
        Status = StatusCodes.Status401Unauthorized;
        Detail = message;

        var errors = new List<ProblemErrorDetail>
        {
            new ProblemErrorDetail
            {
                Code = "401",
                Title = "Unauthorized",
                Detail = message
            }
        };

        Metadata["errors"] =  errors;
    }

    public UnauthorizedError(string message, List<ProblemErrorDetail> errors) : this(message)
    {
        if (errors.Count == 0)
            return;

        Metadata["errors"] =  errors;
    }
}
