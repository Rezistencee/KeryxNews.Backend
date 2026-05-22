namespace KeryxNews.Application.Dtos.User;

public sealed class ChangeProfileRequest
{
    public string FullName { get; set; }
    public string AvatarUrl { get; set; }
}