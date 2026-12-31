using System.Diagnostics;
using AutoMapper;
using FluentResults;
using FluentValidation;
using BlockerSystems.Results.Common;
using BlockerSystems.Results.Errors;
using BlockerSystems.Results.Exceptions;
using Mediator;

namespace BlockerSystems.Middle.Behaviors;

public class ValidatorPipelineBehavior<TMessage, TResponse> : IPipelineBehavior<TMessage,TResponse> where TMessage : IMessage
{
    private readonly IEnumerable<IValidator<TMessage>> _validators;
    private readonly ILogger<ValidatorPipelineBehavior<TMessage, TResponse>> _logger;

    public ValidatorPipelineBehavior(IEnumerable<IValidator<TMessage>> validators, ILogger<ValidatorPipelineBehavior<TMessage, TResponse>> logger)
    {
        _validators = validators;
        _logger = logger;
    }

    public async ValueTask<TResponse> Handle(TMessage message, MessageHandlerDelegate<TMessage, TResponse> next, CancellationToken ct)
    {
        // Stopwatch sw = new Stopwatch();
        var startTime = Stopwatch.GetTimestamp();
        _logger.LogDebug("Attempting validation {Count}", _validators.Count());
        var validatorTasks = _validators
            .Select(validator => validator.ValidateAsync(message, ct))
            .ToList();

        await Task.WhenAll(validatorTasks);
        var taskTime = Stopwatch.GetElapsedTime(startTime);
        _logger.LogDebug("Validation Tasks completed -- {Elapsed}ms", taskTime.Milliseconds);
        var failures = validatorTasks
            .Select(t => t.Result)
            .SelectMany(result => result.Errors)
            .Where(error => error != null)
            .ToList();

        if (failures.Count > 0)
        {
            _logger.LogDebug("Validation issues logged");
            var type = typeof(TResponse);
            var errors = failures
                .GroupBy(x => x.PropertyName)
                .ToDictionary(x => x.Key,
                    x => x.Select(o => new ProblemErrorDetail
                        { Code = o.ErrorCode, Title = o.PropertyName, Detail = o.ErrorMessage }));

            if (type.BaseType?.BaseType != typeof(ResultBase))
                throw new ValidationProblemException(errors);

            var args = type.GetGenericArguments().FirstOrDefault();
            return (TResponse)typeof(Result).GetMethods()
                .First(x => x.Name == "Fail"
                    && x.GetParameters().Length == 1
                    && x.GetGenericArguments().Length == 1
                    && x.GetParameters()[0].ParameterType == typeof(IError))
                .MakeGenericMethod(args!)
                .Invoke(null, [new ValidationProblemError(errors)])!;
        }

        var validationTime = Stopwatch.GetElapsedTime(startTime);
        _logger.LogDebug("Validation completed calling next task. -- {Elapsed}ms", validationTime.Milliseconds);
        return await next(message, ct);
    }
}
