namespace Infrastructure;

public class EmployeeDBContext(DbContextOptions options) : DbContext(options)
{

    #region DB sets

    public DbSet<Employee> Employees { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<LogHistory> LogHistories { get; set; }

    #endregion

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);
        modelBuilder.AddQueryFilterToAllEntitiesAssignableFrom<AuditableEntity>(x => !x.IsDeleted);

    }
    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = new CancellationToken())
    {
        DateTime dateNow = DateTime.Now;
        var entries = ChangeTracker
            .Entries()
            .Where(e => e.Entity is AuditableEntity && (
                    e.State == EntityState.Added
                    || e.State == EntityState.Modified
                    || e.State == EntityState.Deleted)
        );
        foreach (var entityEntry in entries)
        {
            ((AuditableEntity)entityEntry.Entity).ModifiedAtUtc = dateNow;

            if (entityEntry.State == EntityState.Added)
            {
                ((AuditableEntity)entityEntry.Entity).CreatedAtUtc = dateNow;
            }
            if (entityEntry.State == EntityState.Deleted)
            {
                entityEntry.State = EntityState.Modified;
                ((AuditableEntity)entityEntry.Entity).DeletedAtUtc = dateNow;
                ((AuditableEntity)entityEntry.Entity).IsDeleted = true;
            }
        }
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }
}

