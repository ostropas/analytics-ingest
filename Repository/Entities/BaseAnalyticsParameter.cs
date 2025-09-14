using System.ComponentModel.DataAnnotations.Schema;

namespace AnalyticsServer.Model;

public abstract class BaseAnalyticsParameter
{
    [Column("analytics_event_id")]
    public Guid AnalyticsEventId { get; set; }
    [Column("id")]
    public Guid Id { get; set; }
    [Column("name")]
    public string Name { get; set; }
}

public abstract class BaseAnalyticsParameter<T> : BaseAnalyticsParameter
{
    public T Value { get; set; }
}