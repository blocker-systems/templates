using FluentResults;
using BlockerSystems.Results.Common;
using BlockerSystems.Results.Errors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace BlockerSystems.Results.Extensions;

public static class ResultsExtensions
{
    // 200
    public static Ok<T> Ok<T>(this Result<T> result)
    {
        return TypedResults.Ok(result.Value);
    }

    // 201
    public static Created Created<T>(this Result<T> result)
    {
        return TypedResults.Created();
    }

    // 201
    public static CreatedAtRoute CreatedAtRoute<T>(this Result<T> result)
    {
        return TypedResults.CreatedAtRoute();
    }

    // // 202
    // public static IResult Accepted<T>(this Result<T> result)
    // {
    //     return TypedResults.Accepted();
    // }

    // 204
    public static NoContent NoContent<T>(this Result<T> result)
    {
        return TypedResults.NoContent();
    }

    public static ProblemHttpResult Problem<T>(this Result<T> result, bool showExceptions = false)
    {
        var extensions = new Dictionary<string, object?>();
        // var problems = new List<ProblemErrorDetail>();

        var errors = result.Errors
            .Where(x => showExceptions || x.GetType() != typeof(ExceptionError))
            .SelectMany(x => x.Metadata)
            .Where(x => x.Key == "errors")
            .Select(x => x.Value);

       // problems.AddRange(GetProblems(errors));

        // var reasons = result.Errors
        //     .Where(x => showExceptions || x.GetType() != typeof(ExceptionError))
        //     .SelectMany(x => x.Reasons)
        //     .SelectMany(x => x.Metadata)
        //     .Where(x => x.Key == "errors")
        //     .Select(x => x.Value);

        // problems.AddRange(GetProblems(reasons));

        // if (problems.Count > 0)
        //     extensions["errors"] = problems;

        if (errors.Any())
            extensions["errors"] = errors;

        var error = result.Errors[0] as ProblemError;

        var problem = TypedResults.Problem(
            detail: error?.Detail,
            instance: error?.Instance,
            statusCode: error?.Status,
            title: error?.Title,
            type: error?.Type,
            extensions: extensions.Count != 0 ? extensions : null);

        return problem;
    }

    // public static ProblemDetails Problem<T>(this Result<T> result, bool showExceptions = false)
    // {
    //     var extensions = new Dictionary<string, object?>();
    //
    //     var errors = result.Errors
    //         .Where(x => showExceptions || x.GetType() != typeof(ExceptionError))
    //         .SelectMany(x => x.Metadata)
    //         .Where(x => x.Key == "errors")
    //         .Select(x => x.Value);
    //
    //     if (errors.Any())
    //         extensions["errors"] = errors;
    //
    //     var error = result.Errors[0] as ProblemError;
    //
    //     var problem = new ProblemDetails
    //     {
    //         Detail = error?.Detail,
    //         Instance = error?.Instance,
    //         Status = error?.Status,
    //         Title = error?.Title,
    //         Type = error?.Type,
    //         Extensions = extensions
    //     };
    //
    //     return problem;
    // }


    private static List<ProblemErrorDetail> GetProblems(IEnumerable<object> metadata)
    {
        var problems = new List<ProblemErrorDetail>();
        foreach (dynamic errors in metadata)
        {
            foreach (var error in errors)
            {
                if (error is not ProblemErrorDetail detail)
                    continue;

                problems.Add(detail);
            }
        }

        return problems;
    }

    public static bool TryFail<T>(this Result<T> r, out T? result)
    {
        if (r.IsFailed)
        {
            result = default;
            return true;
        }

        result = r.Value;
        return false;
    }
}
