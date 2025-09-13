using AnalyticsServer.Model;
using AnalyticsServer.Response;

namespace AnalyticsServer.Presentation;

public class AnalyticsPresenter(AnalyticsModel analyticsModel) : IAnalyticsPresenter
{
    private AnalyticsModel _analyticsModel = analyticsModel;

    public Task<BaseResponse> AddEvent() => Task.FromResult(Responses.Error("Test"));
}