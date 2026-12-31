using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace BlockerSystems.Middle.Middleware;

public class CorrelationIdMiddleware
{
    private readonly RequestDelegate _next;

    public CorrelationIdMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        context.Request.Headers.TryGetValue("X-Correlation-Id", out var correlationId);
        if (correlationId.Count == 0)
            correlationId = new StringValues($"{Guid.NewGuid()}");

        context.Response.OnStarting(() =>
        {
            context.Response.Headers["X-Correlation-Id"] = correlationId;
            return Task.CompletedTask;
        });

        await _next(context);
    }
}
