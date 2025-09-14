namespace AnalyticsServer.Repository.Entities;

public struct AnalyticsStringParameter(Guid id, Guid analyticsEventId, string name, string value)
{
    public readonly object[] Values = [id, analyticsEventId, name, value];
    public const string TableName = "analytics_string_parameters";
    public const ParameterType PType = ParameterType.String;
}
