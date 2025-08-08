namespace Application.Services.EmployeeManagement;

public interface IEmployeeService 
{
    Task<PaginatedList<EmployeeDomainDto>> GetAllAsync(FilterDomainEmployeesDto model);
    Task<bool> CreateAsync(CreateEmployeeDto model);
    Task<EmployeeByIdDomainDto> GetByIdAsync(Guid id);
    Task<bool> UpdateAsync(UpdateEmployeeDto model);
    Task<bool> DeleteAsync(Guid id);
}
