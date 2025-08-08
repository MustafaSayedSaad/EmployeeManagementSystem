namespace Infrastructure.Repositories.DepartmentManagement;

public class DepartmentRepository(EmployeeDBContext context) : BaseRepository<Department>(context), IDepartmentRepository
{
}
