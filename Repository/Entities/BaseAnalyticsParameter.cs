using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AnalyticsServer.Model;

public abstract class BaseAnalyticsParameter<T>
{
    [Key]
    public long Id { get; set; }
    [ForeignKey("AnalyticsEventId")]
    public long AnalyticsEventId { get; set; }
    
    public string Name { get; set; }
    public T Value { get; set; }
}