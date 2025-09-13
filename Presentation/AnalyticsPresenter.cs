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
            throw new Exception("EventName is required");
        
        if (string.IsNullOrEmpty(request.AppVersion))
            throw new Exception("AppVersion is required");
        
        if (request.UserId == Guid.Empty)
            throw new Exception("UserId is required");

        foreach (var parameter in request.Parameters)
        {
            if (string.IsNullOrEmpty(parameter.Name))
                throw new Exception("Parameter name is required");
            
            if (parameter.Value.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
                throw new Exception("Parameter value is required");
        }
    }
    
    public async Task<BaseResponse> AddEvents(AddEventsRequest request)
    {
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
                    dto.Parameters.Add(new ParameterDTO(parameter.Name, intValue));
                    break;
                }
                
                if (parameter.Value.TryGetDouble(out var value))
                {
                    dto.Parameters.Add(new ParameterDTO(parameter.Name, value));
                    break;
                }
            }
            
            if (parameter.Value.ValueKind is JsonValueKind.False or JsonValueKind.True)
            {
                dto.Parameters.Add(new ParameterDTO(parameter.Name, parameter.Value.GetBoolean()));
                break;
            }

            if (parameter.Value.TryGetDateTime(out var dateTime))
            {
                dto.Parameters.Add(new ParameterDTO(parameter.Name, dateTime));
                break;
            }
            
            if (parameter.Value.TryGetGuid(out var guid))
            {
                dto.Parameters.Add(new ParameterDTO(parameter.Name, guid));
                break;
            }
            
            var str = parameter.Value.GetString();
            if (str is null)
                throw new Exception($"Cant parse parameter {parameter.Name}");
            dto.Parameters.Add(new ParameterDTO(parameter.Name, parameter.Value.GetString() ?? string.Empty));
        }

        return dto;
    }
}