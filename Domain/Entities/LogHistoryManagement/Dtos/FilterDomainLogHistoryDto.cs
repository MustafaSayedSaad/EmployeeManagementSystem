namespace Domain.Entities.LogHistoryManagement.Dtos;

public class FilterDomainLogHistoryDto : PagedInputDto
{
    public string? EmployeeName { get; set; }
}
