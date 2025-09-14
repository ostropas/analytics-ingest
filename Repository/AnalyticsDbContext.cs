using System.Linq.Expressions;
using System.Text;
using ClickHouse.Client.ADO;
using ClickHouse.Client.Copy;
using ClickHouse.Client.Utility;

namespace AnalyticsServer.Model;

public class AnalyticsDbContext(ClickHouseConnection clickHouseConnection, DataSchemeUtil dataSchemeUtil)
{
    private ClickHouseConnection _clickHouseConnection { get; } = clickHouseConnection;
    private DataSchemeUtil _dataSchemeUtil { get; } = dataSchemeUtil;
    
    private static string _cachedInsertSql = null;
    private static List<(string, Func<AnalyticsEvent, object>)> AnalyticsEventProperties = new ()
    {
        (nameof(AnalyticsEvent.Id), ae => ae.Id),
        (nameof(AnalyticsEvent.AppVersion), ae => ae.AppVersion),
        (nameof(AnalyticsEvent.UserId), ae => ae.UserId),
        (nameof(AnalyticsEvent.UserTimestamp), ae => ae.UserTimestamp),
        (nameof(AnalyticsEvent.ServerUTCTimestamp), ae => ae.ServerUTCTimestamp),
        (nameof(AnalyticsEvent.EventName), ae => ae.EventName)
    };

    private string GetInsertSql<T>(IEnumerable<string> names)
    {
        if (!string.IsNullOrWhiteSpace(_cachedInsertSql)) return _cachedInsertSql;
        
        StringBuilder commandSb = new StringBuilder();
        commandSb.Append($"INSERT INTO default.{_dataSchemeUtil.GetTableName<T>()} ");
        
        List<(string, string)> parameters =
            names.Select(n => _dataSchemeUtil.GetPropertyInfo<T>(n)).ToList();

        commandSb.Append($"({string.Join(",",parameters.Select(p => p.Item1))}) ");
        commandSb.Append($"VALUES (");
        commandSb.Append($"{string.Join(", ",parameters.Select(p => "{" + p.Item1 + ":" + p.Item2 + "}"))}");
        commandSb.Append($")");
        return commandSb.ToString();
    }

    private void AddParameter<T>(ClickHouseCommand command, T obj, string name, Func<T, object> propertyLambda)
    {
        var fieldInfo = _dataSchemeUtil.GetPropertyInfo<T>(name);
        command.AddParameter(fieldInfo.Item1, fieldInfo.Item2, propertyLambda.Invoke(obj));
    }
    
    public async Task InsertEventAsync(AnalyticsEvent analyticsEvent)
    {
        await _clickHouseConnection.OpenAsync();

        await using (var command = _clickHouseConnection.CreateCommand())
        {
            foreach (var property in AnalyticsEventProperties)
            {
                AddParameter(command, analyticsEvent, property.Item1, property.Item2);
            }
            command.CommandText = GetInsertSql<AnalyticsEvent>(AnalyticsEventProperties.Select(aep => aep.Item1));
            command.ExecuteNonQuery();
        }
        
        var m = 0;
    }
    
    public async Task InsertEventsAsync(IEnumerable<AnalyticsEvent> analyticsEvents)
    {
        var m = 0;
    }
}