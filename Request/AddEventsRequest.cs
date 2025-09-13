using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AnalyticsServer.Request;

public class AddEventsRequest
{
    [JsonPropertyName("events")]
    [Required]
    public ICollection<AddEventRequest> Events { get; set; }
}