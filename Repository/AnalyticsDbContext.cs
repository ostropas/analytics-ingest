using AnalyticsServer.Repository.Entities;
using Microsoft.EntityFrameworkCore;

namespace AnalyticsServer.Model;

public class AnalyticsDbContext(DbContextOptions<AnalyticsDbContext> options) : DbContext(options)
{
    public DbSet<AnalyticsEvent> AnalyticsEvents { get; set; }
    public DbSet<AnalyticsIntParameter> AnalyticsIntParameters { get; set; }
    public DbSet<AnalyticsDoubleParameter> AnalyticsDoubleParameters { get; set; }
    public DbSet<AnalyticsStringParameter> AnalyticsStringParameters { get; set; }
    public DbSet<AnalyticsBoolParameter> AnalyticsBoolParameters { get; set; }
    public DbSet<AnalyticsGuidParameter> AnalyticsGuidParameters { get; set; }
    public DbSet<AnalyticsDateTimeParameter> AnalyticsDateTimeParameters { get; set; }
}