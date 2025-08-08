using Application.CustomAttributes;

namespace Application.Services.DepartmentManagement.Dtos;

public class CreateDepartmentDto
{
    [NotNullOrEmpty]
    public string Name { get; set; } 
}
