using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AnalyticsServer.Model;

public abstract class BaseAnalyticsParameter
{
    [ForeignKey("analytics_events")]
    public Guid AnalyticsEventId { get; set; }
    [Key]
    public Guid Id { get; set; }
    
    public string Name { get; set; }
}

public abstract class BaseAnalyticsParameter<T> : BaseAnalyticsParameter
{
    public T Value { get; set; }
}