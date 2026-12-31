using FluentResults;
using Jetpack.Start.Services.Models;

namespace Jetpack.Start.Services;

public interface IDemoSvc
{
    Task<Result<IDemo>> GetDemoAsync(string? error = null);
}
