using AnalyticsServer.Model;
using AnalyticsServer.Repository.Entities;
using ClickHouse.Client.ADO;
using ClickHouse.Client.Copy;

namespace AnalyticsServer.Repository;

public class AnalyticsDbContext(ClickHouseConnection _clickHouseConnection) : IDisposable, IAsyncDisposable
{
    private async Task InsertAsync<T>(T[] array, string tableName, int count, Func<T, object[]> getFunc)
    {
        if (count == 0) return;
        object[][] data = new object[count][];
        for (int i = 0; i < count; i++)
        {
            data[i] = getFunc(array[i]);
        }

        await InsertAsync(data, tableName);
    }
    
    private async Task InsertAsync(object[][] data, string tableName)
    {
        _clickHouseConnection.Open();

        using var bulkCopy = new ClickHouseBulkCopy(_clickHouseConnection)
        {
            DestinationTableName = $"default.{tableName}",
        };
        
        await bulkCopy.InitAsync();
        await bulkCopy.WriteToServerAsync(data);
    }
    
    public async Task InsertEventsAsync(AnalyticsEvent[] analyticsEvents, int count) =>
        await InsertAsync(analyticsEvents, AnalyticsEvent.TableName, count, e => e.Values); 
    
    public async Task InsertBooleanParametersAsync(AnalyticsBoolParameter[] parameters, int count) =>
        await InsertAsync(parameters, AnalyticsBoolParameter.TableName, count, e => e.Values); 
    
    public async Task InsertDateTimeParametersAsync(AnalyticsDateTimeParameter[] parameters, int count) =>
        await InsertAsync(parameters, AnalyticsDateTimeParameter.TableName, count, e => e.Values); 
   
    public async Task InsertDoubleTimeParametersAsync(AnalyticsDoubleParameter[] parameters, int count) =>
        await InsertAsync(parameters, AnalyticsDoubleParameter.TableName, count, e => e.Values); 
    
    public async Task InsertGuidParametersAsync(AnalyticsGuidParameter[] parameters, int count) =>
        await InsertAsync(parameters, AnalyticsGuidParameter.TableName, count, e => e.Values); 
    
    public async Task InsertIntParametersAsync(AnalyticsIntParameter[] parameters, int count) =>
        await InsertAsync(parameters, AnalyticsIntParameter.TableName, count, e => e.Values); 
    
    public async Task InsertStringParametersAsync(AnalyticsStringParameter[] parameters, int count) =>
        await InsertAsync(parameters, AnalyticsStringParameter.TableName, count, e => e.Values); 

    public void Dispose()
    {
        _clickHouseConnection.Dispose();
    }

    public async ValueTask DisposeAsync()
    {
        await _clickHouseConnection.DisposeAsync();
    }
}