namespace AnalyticsServer.Repository.Entities;

public struct AnalyticsIntParameter(Guid id, Guid analyticsEventId, string name, int value)
{
    public readonly object[] Values = [id, analyticsEventId, name, value];
    public const string TableName = "analytics_int_parameters";
    public const ParameterType PType = ParameterType.Int;
}
