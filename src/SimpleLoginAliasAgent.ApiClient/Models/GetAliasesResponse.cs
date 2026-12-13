using System.Text.Json.Serialization;

namespace SimpleLoginAliasAgent.ApiClient.Models;

public sealed class GetAliasesResponse
{
    [JsonPropertyName("aliases")]
    public List<Alias> Aliases { get; init; } = [];
}
