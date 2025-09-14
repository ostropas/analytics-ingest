using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AnalyticsServer.Repository.Entities;

namespace AnalyticsServer.Model;

public struct AnalyticsEvent(
    Guid id,
    string appVersion,
    Guid userId,
    DateTime userTimestamp,
    DateTime serverUtcTimestamp,
    string eventName)
{
    public readonly object[] Values = [id, appVersion, userId, userTimestamp, serverUtcTimestamp, eventName];
    public const string TableName = "analytics_events";
}