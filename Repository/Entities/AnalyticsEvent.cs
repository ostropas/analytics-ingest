using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AnalyticsServer.Repository.Entities;

namespace AnalyticsServer.Model;

[Table("analytics_events")]
public class AnalyticsEvent
{
    public Guid Id { get; set; } 
    public string AppVersion { get; set; }
    public Guid UserId { get; set; }
    public DateTime UserTimestamp { get; set; }
    public DateTime ServerUTCTimestamp { get; set; }
    public string EventName { get; set; }
    
    public ICollection<BaseAnalyticsParameter> Parameters { get; set; }
    
    public static List<(string, Func<AnalyticsEvent, object>)> Properties =
    [
        (nameof(Id), ae => ae.Id),
        (nameof(AppVersion), ae => ae.AppVersion),
        (nameof(UserId), ae => ae.UserId),
        (nameof(UserTimestamp), ae => ae.UserTimestamp),
        (nameof(ServerUTCTimestamp), ae => ae.ServerUTCTimestamp),
        (nameof(EventName), ae => ae.EventName)
    ];
}