namespace Application.Services.EmployeeManagement.Dtos;

public class CreateEmployeeDto
{
    [NotNullOrEmpty]
    public string Name { get; set; } = default!;

    [EmailAddress]
    public string Email { get; set; } = default!;

    [NotNullOrDefault]
    public DateTime HireDate { get; set; }

    [NotNullOrDefault]
    public EmployeeStatus Status { get; set; }

    [NotNullOrDefault]
    public Guid DepartmentId { get; set; }
}
