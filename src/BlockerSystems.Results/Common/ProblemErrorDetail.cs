namespace BlockerSystems.Results.Common;

public class ProblemErrorDetail
{
    public string? Code { get; set; } = null!;
    public string? Title { get; set; } = null!;
    public string? Detail { get; set; } = null!;

    public ProblemErrorDetail() { }

    public ProblemErrorDetail(string code, string title, string detail)
    {
        Code = code;
        Title = title;
        Detail = detail;
    }
}
