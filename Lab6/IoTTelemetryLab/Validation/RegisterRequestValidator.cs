using FluentValidation;
using IoTTelemetryLab.Contracts;
namespace IoTTelemetryLab.Validation;
public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.UserName).NotEmpty().Length(3, 50).Matches("^[a-zA-Z0-9_-]+$");
        RuleFor(x => x.Password).NotEmpty().Length(8, 128)
            .Matches("[A-Z]").Matches("[a-z]").Matches("[0-9]").Matches("[^a-zA-Z0-9]");
        RuleFor(x => x.ConfirmPassword).NotEmpty().Equal(x => x.Password);
    }
}
