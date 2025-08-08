namespace Domain.Entities.EmployeeManagement.Dtos;

public class FilterDomainEmployeesDto : PagedInputDto
{
    public string? Name { get; set; }
    public Guid? DepartmentId { get; set; }
    public EmployeeStatus? Status { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}
