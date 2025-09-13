namespace AnalyticsServer.Model;

public class AnalyticsModel
{
    private AnalyticsDbContext _analyticsDbContext;

    public AnalyticsModel(AnalyticsDbContext analyticsDbContext)
    {
        _analyticsDbContext = analyticsDbContext;
    }
}