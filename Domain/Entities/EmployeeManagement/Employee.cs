using Domain.SD.Enums;

namespace Domain.Entities.EmployeeManagement;

public class Employee : AuditableEntity
{
    #region Prop

    public required string Name { get; set; }
    public required string Email { get; set; }
    public required DateOnly HireDate { get; set; }
    public EmployeeStatus Status { get; set; }

    #endregion

    #region Navigation Prop

    [ForeignKey(nameof(Department))]
    public Guid DepartmentId { get; set; }
    public Department Department { get; set; } = default!;

    #endregion
}
