using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AnalyticsServer.Request;

public class AddEventParameterRequest
{
    [JsonPropertyName("name")]
    [Required]
    public string Name { get; set; }
    [JsonPropertyName("value")]
    [Required]
    public JsonElement Value { get; set; }
}