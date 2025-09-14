using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AnalyticsServer.Repository.Entities;

namespace AnalyticsServer.Model;

[Table("analytics_events")]
public class AnalyticsEvent : Entity
{
    public Guid Id { get; set; } 
    public string AppVersion { get; set; }
    public Guid UserId { get; set; }
    public DateTime UserTimestamp { get; set; }
    public DateTime ServerUTCTimestamp { get; set; }
    public string EventName { get; set; }
    
    public ICollection<BaseAnalyticsParameter> Parameters { get; set; }
    
    public override object[] Values => [Id, AppVersion, UserId, UserTimestamp, ServerUTCTimestamp, EventName];
}