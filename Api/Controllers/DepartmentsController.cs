namespace Api.Controllers;

[ApiExplorerSettings(GroupName = Modules.Department)]
[ApiController]
[Route("api/[controller]")]
public class DepartmentsController(IDepartmentService service) : ControllerBase
{
    private readonly IDepartmentService _service = service;

    [HttpGet("GetList")]
    public async Task<IEnumerable<GetListDepartmentDomainDto>> GetListAsync() => await _service.GetListAsync();

    [HttpPost("Create")]
    public async Task<bool> CreateAsync(CreateDepartmentDto model) => await _service.CreateAsync(model);
}
