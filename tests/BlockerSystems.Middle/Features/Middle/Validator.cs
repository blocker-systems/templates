using FluentValidation;

namespace BlockerSystems.Middle.Features.Middle;

public class Validator : AbstractValidator<Request>
{
    public Validator()
    {
        RuleFor(x => x.Error).NotEqual("Validation");
    }
}
