namespace AnalyticsServer.Repository.Entities;

public struct AnalyticsDoubleParameter(Guid id, Guid analyticsEventId, string name, double value)
{
    public readonly object[] Values = [id, analyticsEventId, name, value];
    public const string TableName = "analytics_double_parameters";
    public const ParameterType PType = ParameterType.Double;
}