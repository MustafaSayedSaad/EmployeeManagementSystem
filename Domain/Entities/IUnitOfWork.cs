namespace Domain;

public interface IUnitOfWork : IDisposable
{
    IEmployeeRepository Employees { get; }
    IDepartmentRepository Departments { get; }
    ILogHistoryRepository LogHistories { get; }
    IDatabaseTransaction BeginTransaction();
}
