using System.Text.Json.Serialization;

namespace SimpleLoginAliasAgent.ApiClient.Models;

public sealed class LatestActivity
{
    [JsonPropertyName("action")]
    public string Action { get; init; } = "";

    [JsonPropertyName("timestamp")]
    public long Timestamp { get; init; }

    [JsonPropertyName("contact")]
    public Contact? Contact { get; init; }
}
