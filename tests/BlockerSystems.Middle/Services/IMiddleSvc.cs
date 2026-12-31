using FluentResults;
using BlockerSystems.Middle.Services.Models;

namespace BlockerSystems.Middle.Services;

public interface IMiddleSvc
{
    Task<Result<IMiddle>> GetEndAsync(string? error = null);
}
