using AnalyticsServer.Request;
using AnalyticsServer.Response;

namespace AnalyticsServer.Presentation;

public interface IAnalyticsPresenter
{
   BaseResponse AddEvent(AddEventRequest request);
   public BaseResponse AddEvents(ICollection<AddEventRequest> request);
}