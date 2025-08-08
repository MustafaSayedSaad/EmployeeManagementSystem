namespace Domain.Entities.EmployeeManagement.Dtos;

public class EmployeeDomainDto 
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }
    public Guid DepartmentId { get; set; }
    public required string DepartmentName { get; set; }
    public EmployeeStatus Status { get; set; }
    public required DateOnly HireDate { get; set; }
}
