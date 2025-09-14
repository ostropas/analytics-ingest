using AnalyticsServer.Model;
using ClickHouse.Client.ADO;
using ClickHouse.Client.Copy;

namespace AnalyticsServer.Repository;

public class AnalyticsDbContext(ClickHouseConnection clickHouseConnection, DataSchemeUtil dataSchemeUtil) 
{
    private ClickHouseConnection _clickHouseConnection { get; } = clickHouseConnection;
    private DataSchemeUtil _dataSchemeUtil { get; } = dataSchemeUtil;
    
    public async Task InsertEventsAsync(IEnumerable<AnalyticsEvent> analyticsEvents)
    {
        _clickHouseConnection.Open();

        var data = analyticsEvents
            .Select(ae => AnalyticsEvent.Properties.Select(p => p.Item2(ae)).ToArray());

        using var bulkCopy = new ClickHouseBulkCopy(_clickHouseConnection)
        {
            DestinationTableName = $"default.{_dataSchemeUtil.GetTableName<AnalyticsEvent>()}",
        };
        await bulkCopy.InitAsync();
        await bulkCopy.WriteToServerAsync(data);
    }
}