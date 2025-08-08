namespace Domain.Entities.DepartmentManagement;

public class Department : AuditableEntity
{
    #region Prop

    public required string Name { get; set; }

    #endregion

    #region Navigation Prop

    public ICollection<Employee> Employees { get; set; } = [];


    #endregion
}
