namespace AnalyticsServer.Response;

public static class Responses
{
    public static BaseResponse Ok() => new OkBaseResponse { Status = "OK" };
    public static BaseResponse Error(string message) => new ErrorBaseResponse { Status = "Error", Error = message };
}