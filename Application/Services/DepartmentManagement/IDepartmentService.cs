namespace Application.Services.DepartmentManagement;

public interface IDepartmentService
{
    Task<IEnumerable<GetListDepartmentDomainDto>> GetListAsync();
    Task<bool> CreateAsync(CreateDepartmentDto model);
}
