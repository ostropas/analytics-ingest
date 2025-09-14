using AnalyticsServer.Request;
using AnalyticsServer.Response;

namespace AnalyticsServer.Presentation;

public interface IAnalyticsPresenter
{
   BaseResponse AddEvent(AddEventRequest request);
   BaseResponse AddEvents(AddEventsRequest request);
}