namespace Application.CustomAttributes;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
public class NotNullOrEmptyAttribute(int minLength = 3, int maxLength = 200) : ValidationAttribute
{
    private readonly int minLength = minLength;
    private readonly int maxLength = maxLength;
    protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
    {
        string? convertingObject = value as string;
        string propertyName = validationContext.DisplayName;

        if (string.IsNullOrWhiteSpace(convertingObject))
            throw new UserFriendlyException($"{propertyName} can not be null!");

        if (convertingObject.Length > maxLength)
            throw new UserFriendlyException($"{propertyName} length must be equal to or lower than {maxLength}!");

        if (convertingObject.Length < minLength)
            throw new UserFriendlyException($"{propertyName} length must be equal to or bigger than {minLength}!");

        return ValidationResult.Success!;
    }
}
