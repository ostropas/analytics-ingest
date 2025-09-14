namespace AnalyticsServer.Repository.Entities;

public struct AnalyticsGuidParameter
{
    public const string TableName = "analytics_guid_parameters";
    public readonly object[] Values;

    public AnalyticsGuidParameter(Guid id, Guid analyticsEventId, string name, Guid value, object[] array)
    {
        array[0] = id;
        array[1] = analyticsEventId;
        array[2] = name;
        array[3] = value;
        Values = array;
    }
}