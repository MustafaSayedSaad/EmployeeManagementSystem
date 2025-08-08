namespace Application.Services.EmployeeManagement.Dtos;

public class UpdateEmployeeDto : CreateEmployeeDto
{
    [NotNullOrDefault]
    public Guid Id { get; set; }
}
