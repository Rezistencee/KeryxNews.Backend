namespace KeryxNews.Infrastructure.Persistence.Configuration;

public class TrendingSettings
{
    public double ViewsWeight { get; set; }
    public double CommentsWeight { get; set; }
    public int DaysWindow { get; set; }
}