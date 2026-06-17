namespace KeryxNews.Application.Dtos.Report;

public class ReportDto
{
    public Guid Id { get; set; }

    public string ReporterName { get; set; } = string.Empty;

    public Guid TargetId { get; set; }

    public string TargetType { get; set; } = string.Empty;

    public string TargetName { get; set; } = string.Empty;

    public string Reason { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}