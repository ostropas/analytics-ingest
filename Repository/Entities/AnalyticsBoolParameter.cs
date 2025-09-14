namespace AnalyticsServer.Repository.Entities;

public struct AnalyticsBoolParameter(Guid id, Guid analyticsEventId, string name, bool value)
{
    public readonly object[] Values = [id, analyticsEventId, name, value];
    public const string TableName = "analytics_bool_parameters";
    public const ParameterType PType = ParameterType.Bool;
}