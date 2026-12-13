using System.Text.Json.Serialization;

namespace SimpleLoginAliasAgent.ApiClient.Models;

public sealed class Contact
{
    [JsonPropertyName("email")]
    public string Email { get; init; } = "";

    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonPropertyName("reverse_alias")]
    public string? ReverseAlias { get; init; }
}