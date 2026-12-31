using FluentResults;
using Jetpack.Results.Common;
using Jetpack.Results.Configuration;
using Microsoft.AspNetCore.Http;

namespace Jetpack.Results.Errors;

public class ExceptionError : ProblemError
{
    // public ExceptionError(Exception exception)
    // {
    //     var errors = new List<ProblemErrorDetail>();
    //
    //     errors.Add(new ProblemErrorDetail
    //     {
    //         Code = "500",
    //         Title = exception.Message,
    //         Detail = exception.StackTrace
    //     });
    //
    //     Metadata["errors"] = errors;
    // }

    public ExceptionError(Exception exception)
    {
        if (!ResultsConfig.ShowStackTrace)
            return;

        var errors = new Dictionary<string, IEnumerable<ProblemErrorDetail>>
        {
            {
                "StackTrace",
                new List<ProblemErrorDetail>()
                {
                    new ProblemErrorDetail
                    {
                        Code = "500",
                        Title = "Stack Trace",
                        Detail =  exception.StackTrace
                    }
                }
            }
        };

        Metadata["errors"] = errors;

    }
}
