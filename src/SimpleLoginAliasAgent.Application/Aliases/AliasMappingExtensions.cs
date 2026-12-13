namespace SimpleLoginAliasAgent.Application.Aliases;

public static class AliasMappingExtensions
{
    public static Alias ToModel(this ApiClient.Models.Alias dto) => new()
    {
        Id = dto.Id,
        Email = dto.Email,
        Name = dto.Name,
        Enabled = dto.Enabled,
        CreationTimestamp = dto.CreationTimestamp,
        Note = dto.Note,
        NbBlock = dto.NbBlock,
        NbForward = dto.NbForward,
        NbReply = dto.NbReply,
        SupportPgp = dto.SupportPgp,
        DisablePgp = dto.DisablePgp,
        Pinned = dto.Pinned,
        Mailboxes = dto.Mailboxes.Select(m => m.ToModel()).ToList(),
        LatestActivity = dto.LatestActivity?.ToModel()
    };

    public static Mailbox ToModel(this ApiClient.Models.Mailbox dto) => new()
    {
        Id = dto.Id,
        Email = dto.Email
    };

    public static LatestActivity ToModel(this ApiClient.Models.LatestActivity dto) => new()
    {
        Action = dto.Action,
        Timestamp = dto.Timestamp,
        Contact = dto.Contact?.ToModel()
    };

    public static Contact ToModel(this ApiClient.Models.Contact dto) => new()
    {
        Email = dto.Email,
        Name = dto.Name,
        ReverseAlias = dto.ReverseAlias
    };

    public static IReadOnlyList<Alias> ToModels(
        this IEnumerable<ApiClient.Models.Alias> dtos) =>
        dtos.Select(dto => dto.ToModel()).ToList();
}
