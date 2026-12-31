using FluentValidation;

namespace BlockerSystems.Middle.Features.Default;

public class Validator : AbstractValidator<Request>
{
    public Validator()
    {
        RuleFor(x => x.IsValid).NotEqual("false");
    }
}
