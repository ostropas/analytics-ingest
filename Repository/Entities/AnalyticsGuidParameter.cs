namespace AnalyticsServer.Repository.Entities;

public struct AnalyticsGuidParameter(Guid id, Guid analyticsEventId, string name, Guid value)
{
    public readonly object[] Values = [id, analyticsEventId, name, value];
    public const string TableName = "analytics_guid_parameters";
    public const ParameterType PType = ParameterType.Guid;
}