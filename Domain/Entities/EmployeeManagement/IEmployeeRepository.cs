namespace Domain.Entities.EmployeeManagement;

public interface IEmployeeRepository : IBaseRepository<Employee>
{
    Task<PaginatedList<EmployeeDomainDto>> GetAllAsync(FilterDomainEmployeesDto model);
    Task<bool> IsDublicatedEmailAsync(string email);
}
