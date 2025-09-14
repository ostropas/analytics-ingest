namespace AnalyticsServer.Model;

public abstract class BaseAnalyticsParameter
{
    public Guid AnalyticsEventId { get; set; }
    public Guid Id { get; set; }
    public string Name { get; set; }
    public abstract Type ParameterType { get; }
}

public abstract class BaseAnalyticsParameter<T> : BaseAnalyticsParameter
{
    public T Value { get; set; }
    public override Type ParameterType => typeof(T);
}