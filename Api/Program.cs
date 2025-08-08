var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);

string connectionString = builder.Configuration.GetConnectionString("EmployeeManagementConnection")!;
builder.Services.AddDbContext<EmployeeDBContext>(options =>
{
    options.UseSqlServer(connectionString);
    options.EnableSensitiveDataLogging();
});

builder.Services.InjectedDependencies();
builder.Services.AddAutoMapper(typeof(EmployeeMappingProfile));
builder.Services.AddAutoMapper(typeof(DepartmentMappingProfile));

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddControllers(options =>
{
    options.Filters.Add(new ApiResponseFormatFilter());
});
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(x =>
{
    x.SwaggerDoc(Modules.Employee, new OpenApiInfo
    {
        Title = $"{Shared.EmployeeManagementSystem} {Modules.Employee}",
        Version = Modules.V1
    });
    x.SwaggerDoc(Modules.Department, new OpenApiInfo
    {
        Title = $"{Shared.EmployeeManagementSystem} {Modules.Department}",
        Version = Modules.V1
    });
    x.SwaggerDoc(Modules.Logging, new OpenApiInfo
    {
        Title = $"{Shared.EmployeeManagementSystem} {Modules.Logging}",
        Version = Modules.V1
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(x =>
    {
        x.SwaggerEndpoint($"/swagger/{Modules.Employee}/swagger.json", "Employee_Management v1");
        x.SwaggerEndpoint($"/swagger/{Modules.Department}/swagger.json", "Department_Management v1");
        x.SwaggerEndpoint($"/swagger/{Modules.Logging}/swagger.json", "Logging_Management v1");
        x.DocExpansion(DocExpansion.None);
        x.EnableValidator();
    });
}
app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.UseDeveloperExceptionPage();
app.UseExceptionHandler();
app.MapControllers();
app.UseHttpsRedirection();

await app.RunAsync();
