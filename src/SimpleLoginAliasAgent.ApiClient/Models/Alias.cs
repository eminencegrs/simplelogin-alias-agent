using System.Text.Json.Serialization;

namespace SimpleLoginAliasAgent.ApiClient.Models;

public sealed class Alias
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("email")]
    public string Email { get; init; } = "";

    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonPropertyName("enabled")]
    public bool Enabled { get; init; }

    [JsonPropertyName("creation_timestamp")]
    public long CreationTimestamp { get; init; }

    [JsonPropertyName("note")]
    public string? Note { get; init; }

    [JsonPropertyName("nb_block")]
    public int NbBlock { get; init; }

    [JsonPropertyName("nb_forward")]
    public int NbForward { get; init; }

    [JsonPropertyName("nb_reply")]
    public int NbReply { get; init; }

    [JsonPropertyName("support_pgp")]
    public bool SupportPgp { get; init; }

    [JsonPropertyName("disable_pgp")]
    public bool DisablePgp { get; init; }

    [JsonPropertyName("mailboxes")]
    public List<Mailbox> Mailboxes { get; init; } = [];

    [JsonPropertyName("latest_activity")]
    public LatestActivity? LatestActivity { get; init; }

    [JsonPropertyName("pinned")]
    public bool Pinned { get; init; }
}
