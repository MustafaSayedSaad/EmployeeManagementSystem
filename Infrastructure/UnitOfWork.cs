namespace Infrastructure;

public class UnitOfWork : IUnitOfWork
{
    private readonly EmployeeDBContext _context;

    public IEmployeeRepository Employees { get; }
    public IDepartmentRepository Departments { get; }
    public ILogHistoryRepository LogHistories { get; }

    public UnitOfWork(EmployeeDBContext context)
    {
        _context = context;

        Employees = new EmployeeRepository(_context);
        Departments = new DepartmentRepository(_context);
        LogHistories = new LogHistoryRepository(_context);
    }

    public IDatabaseTransaction BeginTransaction() =>
        new EntityDatabaseTransaction(_context);

    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
            _context.Dispose();
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}
