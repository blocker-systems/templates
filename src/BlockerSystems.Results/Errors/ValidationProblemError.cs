using FluentResults;
using BlockerSystems.Results.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BlockerSystems.Results.Errors;

// https://www.rfc-editor.org/rfc/rfc9457
public sealed class ValidationProblemError : ProblemError, IError
{
    public ValidationProblemError(IDictionary<string, IEnumerable<ProblemErrorDetail>> errors)
    {
        Type = "https://tools.ietf.org/html/rfc9110#section-15.5.21";
        Title = "Unprocessable Content";
        Status = StatusCodes.Status422UnprocessableEntity;
        Detail = "The request failed validation";;

        if (errors.Count == 0)
            return;

        Metadata["errors"] =  errors;
    }

    public ValidationProblemError(List<ProblemErrorDetail> errors)
    {
        Message = "The request failed validation";
        Status = StatusCodes.Status422UnprocessableEntity;

        if (errors.Count == 0)
            return;

        Metadata["errors"] =  errors;
    }

   public ValidationProblemError(string? detail,
        string? instance,
        string? title,
        string? type,
        IDictionary<string, object> errors)
    {
        Detail = detail;
        Instance = instance;
        Status = StatusCodes.Status422UnprocessableEntity;
        Title = title;
        Type = type;

        Metadata["errors"] = errors;
    }

    public ValidationProblemError(Action<ValidationProblemDetails> options)
    {
        var config = new ValidationProblemDetails();
        options?.Invoke(config);

        Detail = config.Detail;
        Instance = config.Instance;
        Status = config.Status ?? Status;
        Title = config.Title;
        Type = config.Type;

        if (config.Errors.Count > 0)
        {
            var errors = new List<ProblemErrorDetail>();
            foreach (var error in config.Errors)
                foreach(var message in error.Value)
                    errors.Add(new ProblemErrorDetail { Title = error.Key, Detail = message });

            Metadata["errors"] = errors;
        }

        if (!config.Extensions.Any())
            return;

        foreach (var extension in config.Extensions)
            Metadata[extension.Key] = extension.Value;
    }
}
