using System.Text.Json;
using AnalyticsServer.Model;
using AnalyticsServer.Request;
using AnalyticsServer.Response;

namespace AnalyticsServer.Presentation;

public class AnalyticsPresenter(AnalyticsModel analyticsModel) : IAnalyticsPresenter
{
    private AnalyticsModel _analyticsModel = analyticsModel;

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
    
    public async Task<BaseResponse> AddEvents(AddEventsRequest request)
    {
        if (request.Events == null || request.Events.Count == 0)
            throw new Exception("No events are provided");
        foreach (var requestEvent in request.Events)
        {
            Validate(requestEvent);
        }
        var dtos = request.Events.Select(ConvertRequestToDto);
        await _analyticsModel.AddEvents(dtos);
        return Responses.Ok();
    }

    public async Task<BaseResponse> AddEvent(AddEventRequest request)
    {
        Validate(request);
        var dto = ConvertRequestToDto(request);
        await _analyticsModel.AddEvent(dto);
        return Responses.Ok();
    }
    
    private AddEventDTO ConvertRequestToDto(AddEventRequest request)
    {
        var dto = new AddEventDTO
        {
            UserId = request.UserId,
            AppVersion = request.AppVersion,
            UserTimestamp = request.UserTimestamp,
            EventName = request.EventName,
            Parameters = new List<ParameterDTO>()
        };

        foreach (var parameter in request.Parameters)
        {
            if (parameter.Value.ValueKind == JsonValueKind.Number)
            {
                if (parameter.Value.TryGetInt32(out var intValue))
                {
                    dto.Parameters.Add(new ParameterDTO(parameter.Key, intValue));
                    continue;
                }
                
                if (parameter.Value.TryGetDouble(out var value))
                {
                    dto.Parameters.Add(new ParameterDTO(parameter.Key, value));
                    continue;
                }
            }
            
            if (parameter.Value.ValueKind is JsonValueKind.False or JsonValueKind.True)
            {
                dto.Parameters.Add(new ParameterDTO(parameter.Key, parameter.Value.GetBoolean()));
                continue;
            }

            if (parameter.Value.TryGetDateTime(out var dateTime))
            {
                dto.Parameters.Add(new ParameterDTO(parameter.Key, dateTime));
                continue;
            }
            
            if (parameter.Value.TryGetGuid(out var guid))
            {
                dto.Parameters.Add(new ParameterDTO(parameter.Key, guid));
                continue;
            }
            
            var str = parameter.Value.GetString();
            if (str is null)
                throw new Exception($"Cant parse parameter {parameter.Key}");
            dto.Parameters.Add(new ParameterDTO(parameter.Key, parameter.Value.GetString() ?? string.Empty));
        }

        return dto;
    }
}