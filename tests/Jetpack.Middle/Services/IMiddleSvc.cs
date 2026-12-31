using FluentResults;
using Jetpack.Middle.Services.Models;

namespace Jetpack.Middle.Services;

public interface IMiddleSvc
{
    Task<Result<IMiddle>> GetEndAsync(string? error = null);
}
