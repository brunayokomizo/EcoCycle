using System.ComponentModel.DataAnnotations;

namespace EcoCycle.Api.ViewModels;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class DecimalScaleAttribute(int scale) : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not decimal number || decimal.Round(number, scale) == number)
        {
            return ValidationResult.Success;
        }

        return new ValidationResult(
            ErrorMessage ?? $"{validationContext.DisplayName} aceita no máximo {scale} casas decimais.");
    }
}
