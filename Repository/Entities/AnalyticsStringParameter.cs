namespace AnalyticsServer.Repository.Entities;

public struct AnalyticsStringParameter
{
    public const string TableName = "analytics_string_parameters";
    public readonly object[] Values;

    public AnalyticsStringParameter(Guid id, Guid analyticsEventId, string name, string value, object[] array)
    {
        array[0] = id;
        array[1] = analyticsEventId;
        array[2] = name;
        array[3] = value;
        Values = array;
    }
}
