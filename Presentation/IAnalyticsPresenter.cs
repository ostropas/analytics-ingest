using AnalyticsServer.Request;
using AnalyticsServer.Response;

namespace AnalyticsServer.Presentation;

public interface IAnalyticsPresenter
{
   Task<BaseResponse> AddEvent(AddEventRequest request);
   Task<BaseResponse> AddEvents(AddEventsRequest request);
}