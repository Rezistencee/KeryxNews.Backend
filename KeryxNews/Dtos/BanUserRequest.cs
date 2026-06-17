namespace KeryxNews.Dtos;

public class BanUserRequest
{
    public string Reason { get; set; } = string.Empty;
    public DateTimeOffset? Until { get; set; }
}