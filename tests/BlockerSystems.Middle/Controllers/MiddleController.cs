using BlockerSystems.Middle.Features.Middle;
using BlockerSystems.Results.Extensions;
using Mediator;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace BlockerSystems.Middle.Controllers;

[ApiController]
[Route("[controller]")]
public class MiddleController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IWebHostEnvironment _environment;

    public MiddleController(IMediator mediator, IWebHostEnvironment environment)
    {
        _mediator = mediator;
        _environment = environment;
    }

    [HttpGet]
    public async Task<Results<Ok<Response>, ProblemHttpResult>> Get([FromQuery] Request request, CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(request, cancellationToken);

        return result switch
        {
            { IsSuccess: true } => result.Ok(),
            { IsSuccess: false } => result.Problem(_environment.IsDevelopment())
        };

        return result.IsSuccess
            ? TypedResults.Ok(result.Value)
            : result.Problem();
    }

    [HttpGet("default")]
    public async Task<Results<Ok<Unit>, ProblemHttpResult>> GetDefault([FromQuery] Features.Default.Request request, CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(request, cancellationToken);

        return result switch
        {
            { IsSuccess: true } => result.Ok(),
            { IsSuccess: false } => result.Problem(_environment.IsDevelopment())
        };

        return result.IsSuccess
            ? TypedResults.Ok(result.Value)
            : result.Problem();
    }
}
