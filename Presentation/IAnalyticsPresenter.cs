using AnalyticsServer.Response;

namespace AnalyticsServer.Presentation;

public interface IAnalyticsPresenter
{
   Task<BaseResponse> AddEvent(); 
}