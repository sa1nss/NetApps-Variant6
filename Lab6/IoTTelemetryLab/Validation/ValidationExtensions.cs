using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc.ModelBinding;
namespace IoTTelemetryLab.Validation;
public static class ValidationExtensions
{
    public static void AddTo(this ValidationResult result, ModelStateDictionary state)
    {
        foreach (var error in result.Errors) state.AddModelError(error.PropertyName, error.ErrorMessage);
    }
}
