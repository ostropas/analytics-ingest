namespace AnalyticsServer.Repository.Entities;

public struct AnalyticsBoolParameter
{
    public const string TableName = "analytics_bool_parameters";
    public readonly object[] Values;

    public AnalyticsBoolParameter(Guid id, Guid analyticsEventId, string name, bool value, object[] array)
    {
        array[0] = id;
        array[1] = analyticsEventId;
        array[2] = name;
        array[3] = value;
        Values = array;
    }
}