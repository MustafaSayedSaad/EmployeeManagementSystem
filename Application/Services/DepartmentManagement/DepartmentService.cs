using Application.Services.DepartmentManagement;

namespace Application.Services.DepartmentManagement;

public class DepartmentService(IUnitOfWork uOW, IMapper mapper) : IDepartmentService
{
    private readonly IUnitOfWork _uOW = uOW;
    private readonly IMapper _mapper = mapper;

    #region CRUD

    public async Task<IEnumerable<GetListDepartmentDomainDto>> GetListAsync()
    {
        var departments = await _uOW.Departments.GetAllAsync();
        return _mapper.Map<IEnumerable<GetListDepartmentDomainDto>>(departments);
    }
    public async Task<bool> CreateAsync(CreateDepartmentDto model)
    {        
        await _uOW.Departments.CreateAsync(_mapper.Map<Department>(model));
        await _uOW.Departments.SaveAsync();
        return true;
    }

    #endregion
}

