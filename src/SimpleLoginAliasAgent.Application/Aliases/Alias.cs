namespace SimpleLoginAliasAgent.Application.Aliases;

public sealed class Alias
{
    public int Id { get; init; }
    public string Email { get; init; } = "";
    public string? Name { get; init; }
    public bool Enabled { get; init; }
    public long CreationTimestamp { get; init; }
    public string? Note { get; init; }
    public int NbBlock { get; init; }
    public int NbForward { get; init; }
    public int NbReply { get; init; }
    public bool SupportPgp { get; init; }
    public bool DisablePgp { get; init; }
    public bool Pinned { get; init; }
    public IReadOnlyList<Mailbox> Mailboxes { get; init; } = [];
    public LatestActivity? LatestActivity { get; init; }
}

public sealed class Mailbox
{
    public int Id { get; init; }
    public string Email { get; init; } = "";
}

public sealed class LatestActivity
{
    public string Action { get; init; } = "";
    public long Timestamp { get; init; }
    public Contact? Contact { get; init; }
}

public sealed class Contact
{
    public string Email { get; init; } = "";
    public string? Name { get; init; }
    public string? ReverseAlias { get; init; }
}
