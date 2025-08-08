namespace Api.Utilities;

public static class InjectedDependenciesExtensions
{
    public static IServiceCollection InjectedDependencies(this IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IEmployeeService, EmployeeService>();
        services.AddScoped<IDepartmentService, DepartmentService>();
        services.AddScoped<ILogHistoryService, LogHistoryService>();

        return services;
    }
}
