namespace AnalyticsServer.Repository.Entities;

public struct AnalyticsDateTimeParameter(Guid id, Guid analyticsEventId, string name, DateTime value)
{
    public readonly object[] Values = [id, analyticsEventId, name, value];
    public const string TableName = "analytics_datetime_parameters";
    public const ParameterType PType = ParameterType.DateTime;
}
