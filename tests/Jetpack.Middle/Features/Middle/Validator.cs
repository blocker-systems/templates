using FluentValidation;

namespace Jetpack.Middle.Features.Middle;

public class Validator : AbstractValidator<Request>
{
    public Validator()
    {
        RuleFor(x => x.Error).NotEqual("Validation");
    }
}
