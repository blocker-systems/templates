using FluentResults;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BlockerSystems.Results.Common;

// https://www.rfc-editor.org/rfc/rfc9457
public class ProblemError : Error
{
    public string? Detail { get; protected set; }
    public string? Instance { get; protected set; }
    public string? Title { get; protected set; }
    public string? Type { get; protected set; }
    public int? Status { get; protected set; } = StatusCodes.Status400BadRequest;

    public ProblemError() : this(null, null, StatusCodes.Status400BadRequest, null, null, null)
    {

    }

    public ProblemError(ProblemDetails problemDetails)
    {
        foreach (var extension in problemDetails.Extensions)
        {
            Metadata[extension.Key] = extension.Value;
        }
    }

    public ProblemError(string? detail,
        string? instance,
        int? statusCode,
        string? title,
        string? type,
        IDictionary<string, object?>? extensions)
    {
        Detail = detail;
        Instance = instance;
        Status = statusCode ?? Status;
        Title = title;
        Type = type;

        if (extensions is null)
            return;

        foreach (var extension in extensions)
        {
            Metadata[extension.Key] = extension.Value;
        }
    }

    public ProblemError(Action<ProblemDetails> options)
    {
        var config = new ProblemDetails();
        options?.Invoke(config);

        Detail = config.Detail;
        Instance = config.Instance;
        Status = config.Status ?? Status;
        Title = config.Title;
        Type = config.Type;

        if (!config.Extensions.Any())
            return;

        foreach (var extension in config.Extensions)
            Metadata[extension.Key] = extension.Value;
    }
}
