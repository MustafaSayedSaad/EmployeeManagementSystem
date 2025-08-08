namespace Api.Controllers;

[ApiExplorerSettings(GroupName = Modules.Employee)]
[ApiController]
[Route("api/[controller]")]
public class EmployeesController(IEmployeeService service) : ControllerBase
{
    private readonly IEmployeeService _service = service;

    [HttpGet("GetAll")]
    public async Task<PaginatedList<EmployeeDomainDto>> GetAllAsync([FromQuery] FilterDomainEmployeesDto model) => await _service.GetAllAsync(model);

    [HttpPost("Create")]
    public async Task<bool> CreateAsync(CreateEmployeeDto model) => await _service.CreateAsync(model);

    [HttpGet("GetById/{id}")]
    public async Task<EmployeeByIdDomainDto> GetByIdAsync([FromRoute] Guid id) => await _service.GetByIdAsync(id);

    [HttpPut("Update")]
    public async Task<bool> UpdateAsync(UpdateEmployeeDto model) => await _service.UpdateAsync(model);

    [HttpDelete("Delete/{id}")]
    public async Task<bool> DeleteAsync([FromRoute] Guid id) => await _service.DeleteAsync(id);
}
