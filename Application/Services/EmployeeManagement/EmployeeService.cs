namespace Application.Services.EmployeeManagement;

public class EmployeeService(IUnitOfWork uOW, IMapper mapper) :  IEmployeeService
{
    private readonly IUnitOfWork _uOW = uOW;
    private readonly IMapper _mapper = mapper;

    #region CRUD

    public async Task<PaginatedList<EmployeeDomainDto>> GetAllAsync(FilterDomainEmployeesDto model) =>
        await _uOW.Employees.GetAllAsync(model);
    public async Task<bool> CreateAsync(CreateEmployeeDto model)
    {
        using var transaction = _uOW.BeginTransaction();
        await CheckDublicatedEmailAsync(model.Email);
        var mapped = _mapper.Map<Employee>(model);
        
        await _uOW.Employees.CreateAsync(mapped);
        await _uOW.Employees.SaveAsync();

        await RecordLogHistoryAsync(ActionType.Creation, mapped.Id);

        await transaction.CommitAsync();
        return true;
    }
    public async Task<EmployeeByIdDomainDto> GetByIdAsync(Guid id)
    {
        var employee = await _uOW.Employees.GetFirstOrDefaultWithoutTrackingAsync(x => x.Id == id) ?? throw new NotFoundException("Employee not found");
        return _mapper.Map<EmployeeByIdDomainDto>(employee);
    }
    public async Task<bool> UpdateAsync(UpdateEmployeeDto model)
    {
        using var transaction = _uOW.BeginTransaction();
        var employee = await _uOW.Employees.GetFirstOrDefaultWithoutTrackingAsync(x => x.Id == model.Id) ?? throw new NotFoundException("Employee not found");

        await CheckDublicatedEmailAsync(model.Email);

        _mapper.Map(model, employee);
        _uOW.Employees.Update(employee);
        await _uOW.Employees.SaveAsync();

        await RecordLogHistoryAsync(ActionType.Updating, employee.Id);

        await transaction.CommitAsync();
        return true;
    }
    public async Task<bool> DeleteAsync(Guid id)
    {
        var employee = await _uOW.Employees.GetFirstOrDefaultWithoutTrackingAsync(x => x.Id == id) ?? throw new NotFoundException("Employee not found");
        _uOW.Employees.Delete(employee);
        await _uOW.Employees.SaveAsync();
        return true;
    }

    #endregion

    #region Private methods

    private async Task CheckDublicatedEmailAsync(string email)
    {
        if (await _uOW.Employees.IsDublicatedEmailAsync(email))
            throw new UserFriendlyException("Email already exists before");
    }
    private async Task RecordLogHistoryAsync(ActionType actionType, Guid employeeId)
    {
        await _uOW.LogHistories.CreateAsync(new LogHistory
        {
            ActionType = actionType,
            EmployeeId = employeeId
        });
        await _uOW.LogHistories.SaveAsync();
    }

    #endregion
}

