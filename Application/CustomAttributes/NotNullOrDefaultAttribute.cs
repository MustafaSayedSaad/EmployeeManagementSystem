namespace Application.CustomAttributes;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
public class NotNullOrDefaultAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
    {
        string propertyName = validationContext.DisplayName;

        if (value is null || IsDefault(value))
            throw new UserFriendlyException($"{propertyName} can not be null!");

        return ValidationResult.Success!;
    }
    private static bool IsDefault(object value)
    {
        var type = value.GetType();
        if (type != typeof(string))
            return value.Equals(Activator.CreateInstance(type));
        return false;
    }
}
