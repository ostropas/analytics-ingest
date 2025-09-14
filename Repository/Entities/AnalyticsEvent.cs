using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AnalyticsServer.Repository.Entities;

namespace AnalyticsServer.Model;

public struct AnalyticsEvent
{
    public const string TableName = "analytics_events";
    public readonly object[] Values;

    public AnalyticsEvent(Guid id,
        string appVersion,
        Guid userId,
        DateTime userTimestamp,
        DateTime serverUtcTimestamp,
        string eventName, object[] array)
    {
        array[0] = id;
        array[1] = appVersion;
        array[2] = userId;
        array[3] = userTimestamp;
        array[4] = serverUtcTimestamp;
        array[5] = eventName;
        
        Values = array;
    }

}