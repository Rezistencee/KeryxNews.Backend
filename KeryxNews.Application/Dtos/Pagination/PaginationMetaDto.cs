namespace KeryxNews.Application.Dtos.Pagination;

public class PaginationMetaDto
{
    public int Page { get; set; }
    public int Limit { get; set; }
    public int Total { get; set; }
}