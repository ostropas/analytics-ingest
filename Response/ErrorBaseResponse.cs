using AnalyticsServer.Model;

namespace AnalyticsServer.Response;

public class ErrorBaseResponse : BaseResponse
{
    public string Error { get; set; }
}