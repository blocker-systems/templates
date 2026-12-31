using FluentResults;
using BlockerSystems.Start.Services.Models;

namespace BlockerSystems.Start.Services;

public interface IDemoSvc
{
    Task<Result<IDemo>> GetDemoAsync(string? error = null);
}
