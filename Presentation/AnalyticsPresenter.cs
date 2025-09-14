using System.Text.Json;
using AnalyticsServer.Model;
using AnalyticsServer.Repository.Entities;
using AnalyticsServer.Request;
using AnalyticsServer.Response;

namespace AnalyticsServer.Presentation;

public class AnalyticsPresenter(AnalyticsModel _analyticsModel, IDataPool _dataPool) : IAnalyticsPresenter
{
    private void Validate(AddEventRequest request)
    {
        if (string.IsNullOrEmpty(request.EventName))
            throw new Exception("event_name is required");
        
        if (string.IsNullOrEmpty(request.AppVersion))
            throw new Exception("app_version is required");
        
        if (request.UserId == Guid.Empty)
            throw new Exception("user_id is required");

        foreach (var parameter in request.Parameters)
        {
            if (string.IsNullOrEmpty(parameter.Key))
                throw new Exception("Parameter name is required");
            
            if (parameter.Value.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
                throw new Exception("Parameter value is required");
        }
    }
    
    public BaseResponse AddEvents(ICollection<AddEventRequest> request)
    {
        if (request == null || request.Count == 0)
            throw new Exception("No events are provided");
        foreach (var requestEvent in request)
        {
            Validate(requestEvent);
        }

        foreach (var requestEvent in request)
        {
            Internal_AddEvent(requestEvent);
        }
        return Responses.Ok();
    }

    public BaseResponse AddEvent(AddEventRequest request)
    {
        Validate(request);
        Internal_AddEvent(request);
        return Responses.Ok();
    }

    private void Internal_AddEvent(AddEventRequest request)
    {
        Convert(request,
            out var analyticsEvent,
            out var boolParameters,
            out var dateTimeParameters,
            out var doubleParameters,
            out var guidParameters,
            out var intParameters,
            out var stringParameters,
            out var parametersCount);
        
        _analyticsModel.AddEvent(analyticsEvent);
        _analyticsModel.AddBoolParameters(boolParameters, parametersCount[typeof(AnalyticsBoolParameter)]);
        _analyticsModel.AddDateTimeParameters(dateTimeParameters, parametersCount[typeof(AnalyticsDateTimeParameter)]);
        _analyticsModel.AddDoubleParameters(doubleParameters, parametersCount[typeof(AnalyticsDoubleParameter)]);
        _analyticsModel.AddGuidParameters(guidParameters, parametersCount[typeof(AnalyticsGuidParameter)]);
        _analyticsModel.AddIntParameters(intParameters, parametersCount[typeof(AnalyticsIntParameter)]);
        _analyticsModel.AddStringParameters(stringParameters, parametersCount[typeof(AnalyticsStringParameter)]);
    }

    private void AddParameter<T>(ref T[] array, Dictionary<Type, int> parametersCount, T value) where T : struct
    {
        var type = typeof(T);
        if (!parametersCount.TryGetValue(type, out int count))
        {
            parametersCount[type] = count = 0;
        }

        if (count == 0)
        {
            array = _dataPool.GetBuffer<T>(5);
        }
        
        if (count >= array.Length)
        {
            var newArray = _dataPool.GetBuffer<T>(array.Length * 2);
            Array.Copy(array, newArray, array.Length);
            _dataPool.ReturnBuffer(array);
            array = newArray;
        }
        
        array[count] = value;
        parametersCount[type] = count + 1;
    }
    
    private void Finish<T>(ref T[] array, Dictionary<Type, int> parametersCount) where T : struct
    {
        var type = typeof(T);
        if (parametersCount.TryGetValue(type, out int count))
        {
            if (count < array.Length)
            {
                var newArray = _dataPool.GetBuffer<T>(count);
                Array.Copy(array, newArray, count);
                _dataPool.ReturnBuffer(array);
                array = newArray;
            }
        }
        else
        {
            _dataPool.ReturnBuffer(array);
        }
    }
    
    private void Convert(AddEventRequest request, 
        out AnalyticsEvent analyticsEvent,
        out AnalyticsBoolParameter[] boolParameters,
        out AnalyticsDateTimeParameter[] dateTimeParameters,
        out AnalyticsDoubleParameter[] doubleParameters,
        out AnalyticsGuidParameter[] guidParameters,
        out AnalyticsIntParameter[] intParameters,
        out AnalyticsStringParameter[] stringParameters,
        out Dictionary<Type, int> parametersCount)
    {
        var id = Guid.NewGuid();
        analyticsEvent = new AnalyticsEvent(id, request.AppVersion, request.UserId, request.UserTimestamp, DateTime.UtcNow, request.EventName); 
        boolParameters = Array.Empty<AnalyticsBoolParameter>();
        dateTimeParameters = Array.Empty<AnalyticsDateTimeParameter>();
        doubleParameters = Array.Empty<AnalyticsDoubleParameter>();
        guidParameters = Array.Empty<AnalyticsGuidParameter>();
        intParameters = Array.Empty<AnalyticsIntParameter>();
        stringParameters = Array.Empty<AnalyticsStringParameter>();
        
        parametersCount = new();
        {
            parametersCount[typeof(AnalyticsBoolParameter)] = 0;
            parametersCount[typeof(AnalyticsDateTimeParameter)] = 0;
            parametersCount[typeof(AnalyticsDoubleParameter)] = 0;
            parametersCount[typeof(AnalyticsGuidParameter)] = 0;
            parametersCount[typeof(AnalyticsIntParameter)] = 0;
            parametersCount[typeof(AnalyticsStringParameter)] = 0;
        }

        foreach (var parameter in request.Parameters)
        {
            if (parameter.Value.ValueKind == JsonValueKind.Number)
            {
                if (parameter.Value.TryGetInt32(out var intValue))
                {
                    var param = new AnalyticsIntParameter(Guid.NewGuid(), id, parameter.Key, intValue);
                    AddParameter(ref intParameters, parametersCount, param);
                    continue;
                }
                
                if (parameter.Value.TryGetDouble(out var value))
                {
                    var param = new AnalyticsDoubleParameter(Guid.NewGuid(), id, parameter.Key, value);
                    AddParameter(ref doubleParameters, parametersCount, param);
                    continue;
                }
            }
            
            if (parameter.Value.ValueKind is JsonValueKind.False or JsonValueKind.True)
            {
                var param = new AnalyticsBoolParameter(Guid.NewGuid(), id, parameter.Key, parameter.Value.GetBoolean());
                AddParameter(ref boolParameters, parametersCount, param);
                continue;
            }

            if (parameter.Value.TryGetDateTime(out var dateTime))
            {
                var param = new AnalyticsDateTimeParameter(Guid.NewGuid(), id, parameter.Key, dateTime);
                AddParameter(ref dateTimeParameters, parametersCount, param);
                continue;
            }
            
            if (parameter.Value.TryGetGuid(out var guid))
            {
                var param = new AnalyticsGuidParameter(Guid.NewGuid(), id, parameter.Key, guid);
                AddParameter(ref guidParameters, parametersCount, param);
                continue;
            }
            
            var str = parameter.Value.GetString();
            if (str is null)
                throw new Exception($"Cant parse parameter {parameter.Key}");
            
            var stringParam = new AnalyticsStringParameter(Guid.NewGuid(), id, parameter.Key, str);
            AddParameter(ref stringParameters, parametersCount, stringParam);
        }
        
        Finish(ref boolParameters, parametersCount);
        Finish(ref dateTimeParameters, parametersCount);
        Finish(ref doubleParameters, parametersCount);
        Finish(ref guidParameters, parametersCount);
        Finish(ref intParameters, parametersCount);
        Finish(ref stringParameters, parametersCount);
    }
}