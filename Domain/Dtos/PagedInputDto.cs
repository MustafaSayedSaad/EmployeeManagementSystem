namespace Domain.Dtos;

public class PagedInputDto
{
    public int MaxResultCount { get; set; } = 10;
    public int PageIndex { get; set; } = 1;
}
