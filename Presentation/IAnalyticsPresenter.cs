using AnalyticsServer.Request;
using AnalyticsServer.Response;

namespace AnalyticsServer.Presentation;

public interface IAnalyticsPresenter
{
   BaseResponse AddEvent(AddEventRequest request);
   BaseResponse AddEvents(ICollection<AddEventRequest> request);
   BaseResponse AddAdjustEvent(string type, HttpContext context);
}