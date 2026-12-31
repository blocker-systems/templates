using BlockerSystems.Results.Common;
using Microsoft.AspNetCore.Mvc;

namespace BlockerSystems.Results.Errors;

// https://www.rfc-editor.org/rfc/rfc9457
public sealed class FlurlError : ProblemError
{
    public FlurlError(ProblemDetails problemDetails)
    {
        Detail = problemDetails.Detail;
        Instance = problemDetails.Instance;
        Status = problemDetails.Status;
        Title = problemDetails.Title;
        Type = problemDetails.Type;

        foreach (var extension in problemDetails.Extensions)
            Metadata[extension.Key] = extension.Value;
    }
}
