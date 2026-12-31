namespace BlockerSystems.Results.Configuration;

public static class ResultsConfig
{
    public static bool ShowStackTrace { get; private set; }

    internal static void Init(ErrorsConfig? config = null)
    {
        ShowStackTrace = config?.ShowStackTrace ?? false;
    }
}
