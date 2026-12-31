namespace BlockerSystems.Results.Exceptions;

public class ProblemException : Exception
{
    public string Error { get; } = null!;

    public ProblemException(string error, string message) : base(message)
    {

    }
}
