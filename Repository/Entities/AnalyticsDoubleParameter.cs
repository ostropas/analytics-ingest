namespace AnalyticsServer.Repository.Entities;

public struct AnalyticsDoubleParameter
{
    public const string TableName = "analytics_double_parameters";
    public readonly object[] Values;

    public AnalyticsDoubleParameter(Guid id, Guid analyticsEventId, string name, double value, object[] array)
    {
        array[0] = id;
        array[1] = analyticsEventId;
        array[2] = name;
        array[3] = value;
        Values = array;
    }
}