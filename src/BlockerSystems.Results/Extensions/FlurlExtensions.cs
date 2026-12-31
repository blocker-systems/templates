using FluentResults;
using BlockerSystems.Results.Errors;
using Microsoft.AspNetCore.Mvc;

namespace BlockerSystems.Results.Extensions;

public static class FlurlExtensions
{
    public static async Task<Result<T>> ToResult<T>(this Exception exception)
    {
        var isFlurlException = exception.GetType().FullName == "Flurl.Http.FlurlHttpException";
        if (!isFlurlException)
            return Result.Fail<T>(new ExceptionalError(exception));

        var method = exception.GetType().GetMethods()
            .FirstOrDefault(m => m.Name == "GetResponseJsonAsync");

        var error = await (Task<ProblemDetails?>) method
            ?.MakeGenericMethod(typeof(ProblemDetails))
            .Invoke(exception, [])!;

        return error is null
            ? Result.Fail<T>(new InternalServerError(exception.Message))
            : Result.Fail<T>(new FlurlError(error));
    }
}
