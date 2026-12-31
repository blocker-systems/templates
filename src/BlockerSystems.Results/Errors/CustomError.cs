using BlockerSystems.Results.Common;
using Microsoft.AspNetCore.Mvc;

namespace BlockerSystems.Results.Errors;

public sealed class CustomError : ProblemError
{
    public CustomError(string? detail,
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
            Metadata[extension.Key] = extension.Value;
    }

    public CustomError(Action<ProblemDetails> options)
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
