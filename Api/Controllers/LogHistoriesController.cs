namespace Api.Controllers;

[ApiExplorerSettings(GroupName = Modules.Logging)]
[ApiController]
[Route("api/[controller]")]
public class LogHistoriesController(ILogHistoryService service) : ControllerBase
{
    private readonly ILogHistoryService _service = service;

    [HttpGet("GetAll")]
    public async Task<PaginatedList<LogHistoryDomainDto>> GetAllAsync([FromQuery] FilterDomainLogHistoryDto model) => await _service.GetAllAsync(model);
}
