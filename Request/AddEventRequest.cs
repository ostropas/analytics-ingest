using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AnalyticsServer.Request;

public class AddEventRequest
{
    [JsonPropertyName("user_id")]
    [Required]
    public Guid UserId { get; set; } 
    
    [JsonPropertyName("app_version")]
    [Required]
    public string AppVersion { get; set; }
    [JsonPropertyName("user_timestamp")]
    [Required]
    public DateTime UserTimestamp { get; set; }
    [JsonPropertyName("event_name")]
    [Required]
    public string EventName { get; set; }
    [JsonPropertyName("parameters")]
    public Dictionary<string, JsonElement> Parameters { get; set; }
}