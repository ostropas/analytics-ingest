using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AnalyticsServer.Model;

[Table("analytics_events")]
public class AnalyticsEvent
{
    [Key]
    public long Id { get; set; } 
    
    public Guid UserId { get; set; }
    public DateTime UserTimestamp { get; set; }
    public DateTime ServerUTCTimestamp { get; set; }
    public string EventName { get; set; }
    
    public ICollection<AnalyticsIntParameter> IntParameters { get; set; }
}