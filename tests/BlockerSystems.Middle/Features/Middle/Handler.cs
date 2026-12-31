using AutoMapper;
using FluentResults;
using BlockerSystems.Middle.Services;
using Mediator;

namespace BlockerSystems.Middle.Features.Middle;

public class Handler : IRequestHandler<Request, Result<Response>>
{
    private readonly IMiddleSvc _middleSvc;
    private readonly IMapper _mapper;
    private readonly ILogger<Handler> _logger;

    public Handler(IMiddleSvc middleSvc, IMapper mapper, ILogger<Handler> logger)
    {
        _middleSvc = middleSvc;
        _mapper = mapper;
        _logger = logger;

    }

    public async ValueTask<Result<Response>> Handle(Request request, CancellationToken cancellationToken)
    {
        var result = await _middleSvc.GetEndAsync(request.Error);

        if (result.IsFailed)
            return result
                .ToResult<Response>();

        var response = _mapper.Map<Response>(result.Value);

        return result.ToResult<Response>();
    }
}
