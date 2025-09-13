using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AnalyticsServer.Repository.Entities;

namespace AnalyticsServer.Model;

[Table("analytics_events")]
public class AnalyticsEvent
{
    [Key]
    public Guid Id { get; set; } 
    public string AppVersion { get; set; }
    public Guid UserId { get; set; }
    public DateTime UserTimestamp { get; set; }
    public DateTime ServerUTCTimestamp { get; set; }
    public string EventName { get; set; }
    
    public ICollection<AnalyticsIntParameter> IntParameters { get; set; }
    public ICollection<AnalyticsDoubleParameter> DoubleParameters { get; set; }
    public ICollection<AnalyticsStringParameter> StringParameters { get; set; }
    public ICollection<AnalyticsBoolParameter> BoolParameters { get; set; }
    public ICollection<AnalyticsGuidParameter> GuidParameters { get; set; }
    public ICollection<AnalyticsDateTimeParameter> DateTimeParameters { get; set; }
}