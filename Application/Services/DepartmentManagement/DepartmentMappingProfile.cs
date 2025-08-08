namespace Application.Services.DepartmentManagement;

public class DepartmentMappingProfile : Profile
{
    public DepartmentMappingProfile()
    {
        CreateMap<CreateDepartmentDto, Department>();
        CreateMap<Department, GetListDepartmentDomainDto>();
    }
}
