using System.Text.Json.Serialization;

namespace SimpleLoginAliasAgent.ApiClient.Models;

public sealed class Mailbox
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("email")]
    public string Email { get; init; } = "";
}
