namespace KeryxNews.Application.Dtos;

public sealed class PageResponseDto<T>
{
    public IEnumerable<T> Items { get; set; }
    public PaginationMetaDto Meta { get; set; }
}