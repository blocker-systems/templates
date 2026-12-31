using BlockerSystems.Results.Common;
using Microsoft.AspNetCore.Http;

namespace BlockerSystems.Results.Errors;

public class ForbiddenError : ProblemError
{
    public ForbiddenError() : this("Forbidden")
    {
    }

    public ForbiddenError(string message)
    {
        Status = StatusCodes.Status403Forbidden;
        Detail = message;

        var errors = new List<ProblemErrorDetail>
        {
            new ProblemErrorDetail
            {
                Code = "403",
                Title = "Forbidden",
                Detail = message
            }
        };

        Metadata["errors"] =  errors;
    }

    public ForbiddenError(string message, List<ProblemErrorDetail> errors) : this(message)
    {
        if (errors.Count == 0)
            return;

        Metadata["errors"] =  errors;
    }
}
