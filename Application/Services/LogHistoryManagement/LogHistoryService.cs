namespace Application.Services.LogHistoryManagement;

public class LogHistoryService(IUnitOfWork uOW) : ILogHistoryService
{
    private readonly IUnitOfWork _uOW = uOW;

    public async Task<PaginatedList<LogHistoryDomainDto>> GetAllAsync(FilterDomainLogHistoryDto model) =>
        await _uOW.LogHistories.GetAllAsync(model);
}

