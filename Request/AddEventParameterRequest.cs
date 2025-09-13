using System.Text.Json;
using System.Text.Json.Serialization;

namespace AnalyticsServer.Request;

public class AddEventParameterRequest
{
    [JsonPropertyName("name")]
    public string Name { get; set; }
    [JsonPropertyName("value")]
    public JsonElement Value { get; set; }
}