using AnalyticsServer.Repository.Entities;
using Microsoft.Extensions.Caching.Memory;

namespace AnalyticsServer.Model;

public class AnalyticsModel(IMemoryCache memoryCache)
{
    private IMemoryCache _memoryCache = memoryCache;

    public void AddEvents(IEnumerable<AddEventDTO> addEventDtos)
    {
        var analyticsEvents = addEventDtos.Select(DtoToAnalyticsEvent).ToList();
        var buffer = _memoryCache.GetOrCreate(MemoryCacheKeys.KAnalyticCacheKey, entry => new List<AnalyticsEvent>());
        buffer.AddRange(analyticsEvents);
        _memoryCache.Set(MemoryCacheKeys.KAnalyticCacheKey, buffer);
    }
    
    public void AddEvent(AddEventDTO addEventDto)
    {
        var analyticsEvents = DtoToAnalyticsEvent(addEventDto);
        var buffer = _memoryCache.GetOrCreate(MemoryCacheKeys.KAnalyticCacheKey, entry => new List<AnalyticsEvent>());
        buffer.AddRange(analyticsEvents);
        _memoryCache.Set(MemoryCacheKeys.KAnalyticCacheKey, buffer);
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
            Parameters = new List<BaseAnalyticsParameter>(),
        };
        
        foreach (var parameter in addEventDto.Parameters)
        {
            switch (parameter.Value)
            {
               case int intValue:
                   analyticsEvent.Parameters.Add(new AnalyticsIntParameter
                   {
                       AnalyticsEventId = eventId,
                       Name = parameter.Name,
                       Value = intValue
                   });
                   break;
                case double doubleValue:
                   analyticsEvent.Parameters.Add(new AnalyticsDoubleParameter
                   {
                       AnalyticsEventId = eventId,
                       Name = parameter.Name,
                       Value = doubleValue
                   });
                   break;
                case bool boolValue:
                   analyticsEvent.Parameters.Add(new AnalyticsBoolParameter()
                   {
                       AnalyticsEventId = eventId,
                       Name = parameter.Name,
                       Value = boolValue
                   });
                   break;
                case Guid guidValue:
                   analyticsEvent.Parameters.Add(new AnalyticsGuidParameter()
                   {
                       AnalyticsEventId = eventId,
                       Name = parameter.Name,
                       Value = guidValue
                   });
                   break;
                case DateTime dateTimeValue:
                    analyticsEvent.Parameters.Add(new AnalyticsDateTimeParameter()
                    {
                        AnalyticsEventId = eventId,
                        Name = parameter.Name,
                        Value = dateTimeValue
                    });
                    break;
                case string stringValue:
                    analyticsEvent.Parameters.Add(new AnalyticsStringParameter()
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