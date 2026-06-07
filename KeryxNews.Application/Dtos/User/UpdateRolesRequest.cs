namespace KeryxNews.Application.Dtos.User;

public class UpdateRolesRequest
{
    public List<string> Roles { get; set; } = new();
}