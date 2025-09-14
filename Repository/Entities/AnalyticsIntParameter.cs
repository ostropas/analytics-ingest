namespace AnalyticsServer.Repository.Entities;

public struct AnalyticsIntParameter
{
    public const string TableName = "analytics_int_parameters";
    public readonly object[] Values;
    
    public AnalyticsIntParameter(Guid id, Guid analyticsEventId, string name, int value, object[] array)
    {
        array[0] = id;
        array[1] = analyticsEventId;
        array[2] = name;
        array[3] = value;
        Values = array;
    }
}
