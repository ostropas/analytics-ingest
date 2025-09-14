namespace AnalyticsServer.Repository.Entities;

public struct AnalyticsDateTimeParameter
{
    public const string TableName = "analytics_datetime_parameters";
    public readonly object[] Values;

    public AnalyticsDateTimeParameter(Guid id, Guid analyticsEventId, string name, DateTime value, object[] array)
    {
        array[0] = id;
        array[1] = analyticsEventId;
        array[2] = name;
        array[3] = value;
        Values = array;
    }

}
