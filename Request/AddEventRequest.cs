using System.Text.Json.Serialization;
using AnalyticsServer.Model;

namespace AnalyticsServer.Request;

public class AddEventRequest
{
    [JsonPropertyName("user_id")]
    public Guid UserId { get; set; } 
    [JsonPropertyName("user_timestamp")]
    public DateTime UserTimestamp { get; set; }
    [JsonPropertyName("event_name")]
    public string EventName { get; set; }
    [JsonPropertyName("parameters")]
    public List<AddEventParameterRequest> Parameters { get; set; }
}