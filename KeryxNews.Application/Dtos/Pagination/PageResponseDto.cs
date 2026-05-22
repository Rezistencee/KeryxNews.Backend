namespace KeryxNews.Application.Dtos.Pagination;

public sealed class PageResponseDto<T>
{
    public IEnumerable<T> Items { get; set; }
    public PaginationMetaDto Meta { get; set; }
}