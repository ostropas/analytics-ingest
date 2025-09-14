using AnalyticsServer.Model;
using AnalyticsServer.Repository.Entities;
using ClickHouse.Client.ADO;
using ClickHouse.Client.Copy;

namespace AnalyticsServer.Repository;

public class AnalyticsDbContext(ClickHouseConnection clickHouseConnection, DataSchemeUtil dataSchemeUtil) 
{
    private ClickHouseConnection _clickHouseConnection { get; } = clickHouseConnection;
    private DataSchemeUtil _dataSchemeUtil { get; } = dataSchemeUtil;
    
    public async Task InsertEventsAsync(ICollection<AnalyticsEvent> analyticsEvents)
    {
        _clickHouseConnection.Open();

        var data = analyticsEvents.Select(ae => ae.Values).ToArray();

        using var bulkCopy = new ClickHouseBulkCopy(_clickHouseConnection)
        {
            DestinationTableName = $"default.{_dataSchemeUtil.GetTableName<AnalyticsEvent>()}",
        };
        
        await bulkCopy.InitAsync();
        await bulkCopy.WriteToServerAsync(data);
    }
    
    public async Task InsertParametersAsync(Type type, IEnumerable<BaseAnalyticsParameter> parameters)
    {
        _clickHouseConnection.Open();

        var data = parameters.Select(p => p.Values).ToArray();

        using var bulkCopy = new ClickHouseBulkCopy(_clickHouseConnection)
        {
            DestinationTableName = $"default.{_dataSchemeUtil.GetTableName(type)}",
        };
        
        await bulkCopy.InitAsync();
        await bulkCopy.WriteToServerAsync(data);
    }
}