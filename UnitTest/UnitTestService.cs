namespace UnitTest;

public class UnitTestService
{

    protected readonly IMapper _mockMapper;


    private bool disposedValue;

    protected UnitTestService()
    {
        _mockMapper = Substitute.For<IMapper>([]);
        CommonServices.Mapper = _mockMapper;
    }

    protected static async Task<(UserFriendlyException exception, string displayName)> GetAnnotationExceptionAsync(object model, ValidationAttribute attribute, object prop)
    {
        ValidationContext validationContext2 = new ValidationContext(model);
        object typeFromHandle = typeof(bool);
        validationContext2.Items[typeFromHandle] = true;
        ValidationContext validationContext = validationContext2;
        PropertyInfo[] properties = validationContext.ObjectType.GetProperties();
        PropertyInfo propertyInfo = properties.FirstOrDefault((PropertyInfo p) => p.GetValue(validationContext.ObjectInstance) == prop)!;
        if ((object)propertyInfo! != null)
        {
            validationContext.MemberName = propertyInfo.Name;
        }
        else
        {
            validationContext.MemberName = properties.First((PropertyInfo p) => p.GetValue(validationContext.ObjectInstance)!.Equals(prop)).Name;
        }

        return (exception: await Assert.ThrowsAsync<UserFriendlyException>(async delegate
        {
            attribute.Validate(prop, validationContext);
            await Task.CompletedTask;
        }), displayName: validationContext.DisplayName);
    }

    protected virtual void Dispose(bool isDisposing)
    {
        if (!disposedValue)
        {
            if (isDisposing)
                _mockMapper.ClearSubstitute();

            CommonServices.Mapper = null!;
            disposedValue = true;
        }
    }

    public void Dispose()
    {
        Dispose(isDisposing: true);
        GC.SuppressFinalize(this);
    }
}

