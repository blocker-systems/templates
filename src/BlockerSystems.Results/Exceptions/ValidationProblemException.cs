using BlockerSystems.Results.Common;

namespace BlockerSystems.Results.Exceptions;

public class ValidationProblemException : Exception
{
    public Dictionary<string, IEnumerable<ProblemErrorDetail>> Errors { get; }


    public ValidationProblemException(Dictionary<string, IEnumerable<ProblemErrorDetail>> errors) : base("Validation Errors")
    {
        Errors = errors;
    }
}
