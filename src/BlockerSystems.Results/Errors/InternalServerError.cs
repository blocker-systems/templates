using BlockerSystems.Results.Common;
using Microsoft.AspNetCore.Http;

namespace BlockerSystems.Results.Errors;

public sealed class InternalServerError : ProblemError
{
    public InternalServerError() : this("Internal Server Error")
    {
    }

    public InternalServerError(string message)
    {
        Status = StatusCodes.Status500InternalServerError;
        Detail = message;

        var errors = new List<ProblemErrorDetail>
        {
            new ProblemErrorDetail
            {
                Code = "500",
                Title = "Internal Server",
                Detail = message
            }
        };

        Metadata["errors"] =  errors;
    }

    public InternalServerError(string message, List<ProblemErrorDetail> errors) : this(message)
    {
        if (errors.Count == 0)
            return;

        Metadata["errors"] =  errors;
    }
}
