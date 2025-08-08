namespace Domain.Entities.LogHistoryManagement;

public interface ILogHistoryRepository : IBaseRepository<LogHistory>
{
    Task<PaginatedList<LogHistoryDomainDto>> GetAllAsync(FilterDomainLogHistoryDto model);
}
