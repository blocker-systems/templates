using BlockerSystems.Results.Common;

namespace BlockerSystems.End;

public class Errors
{
    public static readonly List<ProblemErrorDetail> BadRequestErrors = new List<ProblemErrorDetail>
    {
        new ProblemErrorDetail { Code = "102", Title = "Bad Request", Detail = "Bad Request Details" },
        new ProblemErrorDetail { Code = "103", Title = "Forbidden", Detail = "Forbidden Details" }
    };

    public static readonly List<ProblemErrorDetail> NotFoundErrors = new List<ProblemErrorDetail>
    {
        new ProblemErrorDetail { Code = "101", Title = "Not Found", Detail = $"Record with id 123 not found." }
    };

    public static readonly List<ProblemErrorDetail> InternalServerErrors = new List<ProblemErrorDetail>
    {
        new ProblemErrorDetail { Code = "104", Title = "Internal Server Error", Detail = "Sorry we are working on it." }
    };
}
