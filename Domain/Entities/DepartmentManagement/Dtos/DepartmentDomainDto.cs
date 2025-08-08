namespace Domain.Entities.DepartmentManagement.Dtos;

public class GetListDepartmentDomainDto 
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
}
