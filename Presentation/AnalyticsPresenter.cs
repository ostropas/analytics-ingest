using System.Text.Json;
using AnalyticsServer.Model;
using AnalyticsServer.Request;
using AnalyticsServer.Response;

namespace AnalyticsServer.Presentation;

public class AnalyticsPresenter(AnalyticsModel analyticsModel) : IAnalyticsPresenter
{
    private AnalyticsModel _analyticsModel = analyticsModel;

    public async Task<BaseResponse> AddEvent(AddEventRequest request)
    {
        var dto = new AddEventDTO
        {
            UserId = request.UserId,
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
                return await Task.FromResult(Responses.Error($"Cant parse parameter {parameter.Name}"));
            dto.Parameters.Add(new ParameterDTO(parameter.Name, parameter.Value.GetString() ?? string.Empty));
        }

        await _analyticsModel.AddEvent(dto);
        return Responses.Ok();
    }
}