namespace Infrastructure.Repositories.LogHistoryManagement;

public class LogHistoryRepository(EmployeeDBContext context) : BaseRepository<LogHistory>(context), ILogHistoryRepository
{
    public async Task<PaginatedList<LogHistoryDomainDto>> GetAllAsync(FilterDomainLogHistoryDto model)

    {
        var query = ApplyFilter(model);

        var userList = query.Select(x => new LogHistoryDomainDto
        {
            Id = x.Id,
            EmployeeName = x.Employee.Name,
            ActionType = x.ActionType
        });
        return new PaginatedList<LogHistoryDomainDto>(await userList.PageBy(model.PageIndex, model.MaxResultCount).ToListAsync(), await userList.LongCountAsync());
    }

    private IQueryable<LogHistory> ApplyFilter(FilterDomainLogHistoryDto model) =>
        _context.LogHistories
        .AsSplitQuery()
        .Include(a => a.Employee)
        .AsNoTracking()
        .Where(x => model.EmployeeName == null || x.Employee.Name.Contains(model.EmployeeName!))
        .OrderByDescending(x => x.CreatedAtUtc)
        .AsQueryable();
}
