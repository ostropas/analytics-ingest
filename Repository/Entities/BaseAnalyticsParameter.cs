using AnalyticsServer.Repository.Entities;

namespace AnalyticsServer.Model;

public abstract class BaseAnalyticsParameter : Entity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid AnalyticsEventId { get; set; }
    public string Name { get; set; }
}

public abstract class BaseAnalyticsParameter<T> : BaseAnalyticsParameter
{
    public T Value { get; set; }
    public override object[] Values => [Id, AnalyticsEventId, Name, Value];
}