using FluentValidation;
using IoTTelemetryLab.Contracts;
using IoTTelemetryLab.Settings;
using Microsoft.Extensions.Options;
namespace IoTTelemetryLab.Validation;
public class CreateReadingRequestValidator : AbstractValidator<CreateReadingRequest>
{
    public CreateReadingRequestValidator(IOptions<TelemetrySettings> options)
    {
        var limits = options.Value;
        RuleFor(x => x.Value).NotNull().Must(v => v.HasValue && double.IsFinite(v.Value)
            && v.Value >= limits.MinValue && v.Value <= limits.MaxValue)
            .WithMessage("Value must be within configured limits.");
        RuleFor(x => x.Timestamp).Must(t => !t.HasValue || t.Value.ToUniversalTime() <= DateTime.UtcNow.AddMinutes(1));
        RuleFor(x => x.Pipe).Must(p => p is 15 or 25 or 40)
            .WithMessage("Pipe must be 15, 25 or 40 mm.");
    }
}
