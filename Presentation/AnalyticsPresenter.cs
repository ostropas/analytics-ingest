using System.Text;
using System.Text.Json;
using AnalyticsServer.Model;
using AnalyticsServer.Model.Pool;
using AnalyticsServer.Repository.Entities;
using AnalyticsServer.Request;
using AnalyticsServer.Response;

namespace AnalyticsServer.Presentation;

public class AnalyticsPresenter : IAnalyticsPresenter
{
    private const string KUserId = "user_id";
    private const string KAppVersion = "app_version";

    private static HashSet<string> StringAdjustParams = new HashSet<string>()
    {
        "app_id"
    };

    private readonly AnalyticsModel _analyticsModel;
    private readonly IDataPool _dataPool;
    private readonly IObjectPool _objectPool;
    private readonly ILogger<AnalyticsPresenter> _logger;

    public AnalyticsPresenter(AnalyticsModel analyticsModel, IDataPool dataPool, IObjectPool objectPool,
        ILogger<AnalyticsPresenter> logger)
    {
        _analyticsModel = analyticsModel;
        _dataPool = dataPool;
        _objectPool = objectPool;
        _logger = logger;
    }

    private void Validate(AddEventRequest request)
    {
        if (string.IsNullOrEmpty(request.EventName))
            throw new Exception("event_name is required");

        if (string.IsNullOrEmpty(request.AppVersion))
            throw new Exception("app_version is required");

        if (request.UserId == Guid.Empty)
            throw new Exception("user_id is required");

        if (request.Parameters != null)
        {
            foreach (var parameter in request.Parameters)
            {
                if (string.IsNullOrEmpty(parameter.Key))
                    throw new Exception("Parameter name is required");

                if (parameter.Value.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
                    throw new Exception("Parameter value is required");
            }
        }
    }

    public BaseResponse AddEvent(AddEventRequest request)
    {
        Validate(request);
        var converter = Convert(request);
        Internal_AddEvent(converter);
        return Responses.Ok();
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
            var converter = Convert(requestEvent);
            Internal_AddEvent(converter);
        }

        return Responses.Ok();
    }

    public BaseResponse AddAdjustEvent(string type, HttpContext context)
    {
        var converter = Convert(type, context);
        Internal_AddEvent(converter);
        return Responses.Ok();
    }

    private ParametersConverter Convert(string type, HttpContext context)
    {
        var eventId = Guid.NewGuid();
        var query = context.Request.Query;

        StringBuilder? sb = null;
        Guid userId = Guid.Empty;
        string appVersion = string.Empty;

        if (query.TryGetValue(KUserId, out var userIdValue))
        {
            if (Guid.TryParse(userIdValue.ToString(), out var userIdRes))
            {
                userId = userIdRes;
            }
            else
            {
                sb ??= new StringBuilder();
                sb.AppendLine($"Adjust event {type} with incorrect parameter user_id {userIdValue.ToString()}");
            }
        }
        else
        {
            sb ??= new StringBuilder();
            sb.AppendLine($"Adjust event {type} without parameter user_id");
        }

        if (query.TryGetValue(KAppVersion, out var appVersionValue))
        {
            appVersion = appVersionValue.ToString();
        }
        else
        {
            sb ??= new StringBuilder();
            sb.AppendLine($"Adjust event {type} without parameter app_version");
        }

        var eventArray = _objectPool.Rent(6);
        var evt = new AnalyticsEvent(eventId, appVersion, userId, DateTime.UtcNow, DateTime.UtcNow, $"adjust_{type}",
            eventArray);
        var converter = new ParametersConverter(evt, _objectPool, _dataPool);

        foreach (var queryItem in query)
        {
            if (queryItem.Key == KUserId || queryItem.Key == KAppVersion) continue;
            var val = queryItem.Value;

            if (StringAdjustParams.Contains(queryItem.Key))
            {
                converter.AddParameter(eventId, queryItem.Key, val.ToString());
                continue;
            }

            if (int.TryParse(val, out var intVal))
            {
                converter.AddParameter(eventId, queryItem.Key, intVal);
                continue;
            }

            if (double.TryParse(val, out var doubleVal))
            {
                converter.AddParameter(eventId, queryItem.Key, doubleVal);
                continue;
            }

            if (bool.TryParse(val, out var boolVal))
            {
                converter.AddParameter(eventId, queryItem.Key, boolVal);
                continue;
            }

            if (DateTime.TryParse(val, out var dateTimeVal))
            {
                converter.AddParameter(eventId, queryItem.Key, dateTimeVal);
                continue;
            }

            if (Guid.TryParse(val, out var guidVal))
            {
                converter.AddParameter(eventId, queryItem.Key, guidVal);
                continue;
            }

            converter.AddParameter(eventId, queryItem.Key, val.ToString());
        }

        if (sb != null)
        {
            var request = context.Request;
            var url = $"{request.Scheme}://{request.Host}{request.Path}{request.QueryString}";
            sb.AppendLine($"Url: {url}");
            _logger.LogInformation(sb.ToString());
        }

        converter.CopyArrays();

        return converter;
    }

    private ParametersConverter Convert(AddEventRequest request)
    {
        var id = Guid.NewGuid();
        var eventArray = _objectPool.Rent(6);
        var analyticsEvent = new AnalyticsEvent(id, request.AppVersion, request.UserId, request.UserTimestamp,
            DateTime.UtcNow, request.EventName, eventArray);
        var converter = new ParametersConverter(analyticsEvent, _objectPool, _dataPool);

        if (request.Parameters == null) return converter;

        foreach (var parameter in request.Parameters)
        {
            if (parameter.Value.ValueKind == JsonValueKind.Number)
            {
                if (parameter.Value.TryGetInt32(out var intValue))
                {
                    converter.AddParameter(id, parameter.Key, intValue);
                    continue;
                }

                if (parameter.Value.TryGetDouble(out var value))
                {
                    converter.AddParameter(id, parameter.Key, value);
                    continue;
                }
            }

            if (parameter.Value.ValueKind is JsonValueKind.False or JsonValueKind.True)
            {
                converter.AddParameter(id, parameter.Key, parameter.Value.GetBoolean());
                continue;
            }

            if (parameter.Value.TryGetDateTime(out var dateTime))
            {
                converter.AddParameter(id, parameter.Key, dateTime);
                continue;
            }

            if (parameter.Value.TryGetGuid(out var guid))
            {
                converter.AddParameter(id, parameter.Key, guid);
                continue;
            }

            var str = parameter.Value.GetString();
            if (str is null)
                throw new Exception($"Cant parse parameter {parameter.Key}");

            converter.AddParameter(id, parameter.Key, str);
        }

        converter.CopyArrays();
        return converter;
    }

    private void Internal_AddEvent(ParametersConverter converter)
    {
        var parametersCount = converter.ParametersCount;
        _analyticsModel.AddEvent(converter.AnalyticsEvent);
        _analyticsModel.AddBoolParameters(converter.BoolParameters, parametersCount[typeof(AnalyticsBoolParameter)]);
        _analyticsModel.AddDateTimeParameters(converter.DateTimeParameters,
            parametersCount[typeof(AnalyticsDateTimeParameter)]);
        _analyticsModel.AddDoubleParameters(converter.DoubleParameters,
            parametersCount[typeof(AnalyticsDoubleParameter)]);
        _analyticsModel.AddGuidParameters(converter.GuidParameters, parametersCount[typeof(AnalyticsGuidParameter)]);
        _analyticsModel.AddIntParameters(converter.IntParameters, parametersCount[typeof(AnalyticsIntParameter)]);
        _analyticsModel.AddStringParameters(converter.StringParameters,
            parametersCount[typeof(AnalyticsStringParameter)]);
    }
}