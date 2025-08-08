namespace Domain.Entities.LogHistoryManagement.Dtos;

public class LogHistoryDomainDto
{
    public Guid Id { get; set; }
    public ActionType ActionType { get; set; }
    public required string EmployeeName { get; set; }
}
