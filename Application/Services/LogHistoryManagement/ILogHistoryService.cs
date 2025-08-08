namespace Application.Services.LogHistoryManagement;

public interface ILogHistoryService
{
    Task<PaginatedList<LogHistoryDomainDto>> GetAllAsync(FilterDomainLogHistoryDto model);
}
