namespace KeryxNews.Domain.Entities;

public class Report : BaseAuditEntity
{
    public Guid Id { get; private set; }

    public Guid ReporterId { get; private set; }

    public Guid TargetId { get; private set; }

    public EntityType TargetType { get; private set; }

    public string Reason { get; private set; }

    private Report() { }

    public Report(Guid reporterId, Guid targetId, EntityType targetType, string reason)
    {
        Id = Guid.NewGuid();

        ReporterId = reporterId;
        TargetId = targetId;
        TargetType = targetType;
        Reason = reason;

        CreatedAt = DateTime.UtcNow;
    }
}