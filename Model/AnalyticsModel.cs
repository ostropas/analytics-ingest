using AnalyticsServer.Repository.Entities;

namespace AnalyticsServer.Model;

public class AnalyticsModel
{
    private AnalyticsDbContext _analyticsDbContext;

    public AnalyticsModel(AnalyticsDbContext analyticsDbContext)
    {
        _analyticsDbContext = analyticsDbContext;
    }

    public async Task AddEvents(IEnumerable<AddEventDTO> addEventDtos)
    {
        var analyticsEvent = addEventDtos.Select(DtoToAnalyticsEvent);
        await _analyticsDbContext.AnalyticsEvents.AddRangeAsync(analyticsEvent);
        await _analyticsDbContext.SaveChangesAsync();
    }
    
    public async Task AddEvent(AddEventDTO addEventDto)
    {
        var analyticsEvent = DtoToAnalyticsEvent(addEventDto);
        await _analyticsDbContext.AnalyticsEvents.AddAsync(analyticsEvent);
        await _analyticsDbContext.SaveChangesAsync();
    }

    private AnalyticsEvent DtoToAnalyticsEvent(AddEventDTO addEventDto)
    {
        Guid eventId = Guid.NewGuid();
        var analyticsEvent = new AnalyticsEvent
        {
            Id = eventId,
            AppVersion = addEventDto.AppVersion,
            UserId = addEventDto.UserId,
            UserTimestamp = addEventDto.UserTimestamp,
            EventName = addEventDto.EventName,
            ServerUTCTimestamp = DateTime.UtcNow,
            BoolParameters = new List<AnalyticsBoolParameter>(),
            IntParameters = new List<AnalyticsIntParameter>(),
            DoubleParameters = new List<AnalyticsDoubleParameter>(),
            StringParameters = new List<AnalyticsStringParameter>(),
            GuidParameters = new List<AnalyticsGuidParameter>(),
            DateTimeParameters = new List<AnalyticsDateTimeParameter>()
        };
        
        foreach (var parameter in addEventDto.Parameters)
        {
            switch (parameter.Value)
            {
               case int intValue:
                   analyticsEvent.IntParameters.Add(new AnalyticsIntParameter
                   {
                       AnalyticsEventId = eventId,
                       Name = parameter.Name,
                       Value = intValue
                   });
                   break;
                case double doubleValue:
                   analyticsEvent.DoubleParameters.Add(new AnalyticsDoubleParameter
                   {
                       AnalyticsEventId = eventId,
                       Name = parameter.Name,
                       Value = doubleValue
                   });
                   break;
                case bool boolValue:
                   analyticsEvent.BoolParameters.Add(new AnalyticsBoolParameter()
                   {
                       AnalyticsEventId = eventId,
                       Name = parameter.Name,
                       Value = boolValue
                   });
                   break;
                case Guid guidValue:
                   analyticsEvent.GuidParameters.Add(new AnalyticsGuidParameter()
                   {
                       AnalyticsEventId = eventId,
                       Name = parameter.Name,
                       Value = guidValue
                   });
                   break;
                case DateTime dateTimeValue:
                    analyticsEvent.DateTimeParameters.Add(new AnalyticsDateTimeParameter()
                    {
                        AnalyticsEventId = eventId,
                        Name = parameter.Name,
                        Value = dateTimeValue
                    });
                    break;
                case string stringValue:
                    analyticsEvent.StringParameters.Add(new AnalyticsStringParameter()
                    {
                        AnalyticsEventId = eventId,
                        Name = parameter.Name,
                        Value = stringValue
                    });
                    break;
                default:
                    throw new Exception("Unknown parameter type");
            }
        }

        return analyticsEvent;
    }
}