using AnalyticsServer.Model;
using AnalyticsServer.Repository.Entities;
using ClickHouse.Client.ADO;
using ClickHouse.Client.Copy;

namespace AnalyticsServer.Repository;

public interface IAnalyticsDbContext : IDisposable
{
    public Task InsertEventsAsync(AnalyticsEvent[] analyticsEvents, int count, CancellationToken cancellationToken);
    public Task InsertBooleanParametersAsync(AnalyticsBoolParameter[] parameters, int count,
        CancellationToken cancellationToken);
    public Task InsertDateTimeParametersAsync(AnalyticsDateTimeParameter[] parameters, int count,
        CancellationToken cancellationToken);
    public Task InsertDoubleTimeParametersAsync(AnalyticsDoubleParameter[] parameters, int count,
        CancellationToken cancellationToken);
    public Task InsertGuidParametersAsync(AnalyticsGuidParameter[] parameters, int count,
        CancellationToken cancellationToken);
    public Task InsertIntParametersAsync(AnalyticsIntParameter[] parameters, int count,
        CancellationToken cancellationToken);
    public Task InsertStringParametersAsync(AnalyticsStringParameter[] parameters, int count,
        CancellationToken cancellationToken);
}

public class AnalyticsDbContext(ClickHouseConnection _clickHouseConnection) : IAnalyticsDbContext
{
    private async Task InsertAsync<T>(T[] array, string tableName, int count, CancellationToken cancellationToken, Func<T, object[]> getFunc)
    {
        if (count == 0) return;
        object[][] data = new object[count][];
        for (int i = 0; i < count; i++)
        {
            data[i] = getFunc(array[i]);
        }

        await InsertAsync(data, tableName, cancellationToken);
    }
    
    private async Task InsertAsync(object[][] data, string tableName, CancellationToken cancellationToken)
    {
        _clickHouseConnection.Open();

        using var bulkCopy = new ClickHouseBulkCopy(_clickHouseConnection)
        {
            DestinationTableName = $"default.{tableName}",
        };
        
        await bulkCopy.InitAsync();
        await bulkCopy.WriteToServerAsync(data, cancellationToken);
    }
    
    public async Task InsertEventsAsync(AnalyticsEvent[] analyticsEvents, int count, CancellationToken cancellationToken) =>
        await InsertAsync(analyticsEvents, AnalyticsEvent.TableName, count, cancellationToken, e => e.Values); 
    
    public async Task InsertBooleanParametersAsync(AnalyticsBoolParameter[] parameters, int count, CancellationToken cancellationToken) =>
        await InsertAsync(parameters, AnalyticsBoolParameter.TableName, count, cancellationToken, e => e.Values); 
    
    public async Task InsertDateTimeParametersAsync(AnalyticsDateTimeParameter[] parameters, int count, CancellationToken cancellationToken) =>
        await InsertAsync(parameters, AnalyticsDateTimeParameter.TableName, count, cancellationToken, e => e.Values); 
   
    public async Task InsertDoubleTimeParametersAsync(AnalyticsDoubleParameter[] parameters, int count, CancellationToken cancellationToken) =>
        await InsertAsync(parameters, AnalyticsDoubleParameter.TableName, count, cancellationToken, e => e.Values); 
    
    public async Task InsertGuidParametersAsync(AnalyticsGuidParameter[] parameters, int count, CancellationToken cancellationToken) =>
        await InsertAsync(parameters, AnalyticsGuidParameter.TableName, count, cancellationToken, e => e.Values); 
    
    public async Task InsertIntParametersAsync(AnalyticsIntParameter[] parameters, int count, CancellationToken cancellationToken) =>
        await InsertAsync(parameters, AnalyticsIntParameter.TableName, count, cancellationToken, e => e.Values); 
    
    public async Task InsertStringParametersAsync(AnalyticsStringParameter[] parameters, int count, CancellationToken cancellationToken) =>
        await InsertAsync(parameters, AnalyticsStringParameter.TableName, count, cancellationToken, e => e.Values); 

    public void Dispose()
    {
        _clickHouseConnection.Dispose();
    }
}