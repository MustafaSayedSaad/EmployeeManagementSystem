namespace Domain.Entities.LogHistoryManagement;

public class LogHistory : AuditableEntity
{
    #region Prop

    public ActionType ActionType { get; set; }

    #endregion

    #region Navigation Prop

    [ForeignKey(nameof(Employee))]
    public Guid EmployeeId { get; set; }
    public Employee Employee { get; set; } = default!;

    #endregion
}
