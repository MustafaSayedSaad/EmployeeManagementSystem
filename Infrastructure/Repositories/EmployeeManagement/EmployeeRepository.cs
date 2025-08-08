namespace Infrastructure.Repositories.EmployeeManagement;

public class EmployeeRepository(EmployeeDBContext context) : BaseRepository<Employee>(context), IEmployeeRepository
{
    public async Task<PaginatedList<EmployeeDomainDto>> GetAllAsync(FilterDomainEmployeesDto model)

    {
        var query = ApplyFilter(model);

        var userList = query.Select(x => new EmployeeDomainDto
        {
            Id = x.Id,
            Name = x.Name,
            Email = x.Email,
            HireDate = x.HireDate,
            DepartmentId = x.DepartmentId,
            DepartmentName = x.Department.Name,
            Status = x.Status
        });
        return new PaginatedList<EmployeeDomainDto>(await userList.PageBy(model.PageIndex, model.MaxResultCount).ToListAsync(), await userList.LongCountAsync());
    }

    public async Task<bool> IsDublicatedEmailAsync(string email) =>
        await _context.Employees.AnyAsync(x => x.Email == email);

    private IQueryable<Employee> ApplyFilter(FilterDomainEmployeesDto model) =>
        _context.Employees
        .AsSplitQuery()
        .Include(a => a.Department)
        .AsNoTracking()
        .Where(x => model.Name == null || x.Name.Contains(model.Name!))
        .Where(x => model.DepartmentId == null || model.DepartmentId == Guid.Empty || x.DepartmentId == model.DepartmentId)
        .Where(x => model.Status == null || x.Status == model.Status)
        .Where(x => (model.StartDate == null || model.EndDate == null) ||
                    (x.CreatedAtUtc >= model.StartDate && x.CreatedAtUtc <= model.EndDate))
        .OrderByDescending(x => x.CreatedAtUtc)
        .AsQueryable();
}
