using SimpleLoginAliasAgent.ApiClient;

namespace SimpleLoginAliasAgent.Application.Aliases;

public sealed class AliasesService(ISimpleLoginApiClient client) : IAliasesService
{
    private const int PageSize = 20;

    public async Task<IReadOnlyList<Alias>> GetAllAliasesAsync(
        CancellationToken cancellationToken = default)
    {
        var aliases = new List<Alias>();

        for (var pageId = 0; ; pageId++)
        {
            var page = await client.GetAliasesAsync(pageId, cancellationToken);
            aliases.AddRange(page.Aliases.ToModels());

            if (page.Aliases.Count < PageSize)
                return aliases;
        }
    }
}

public interface IAliasesService
{
    Task<IReadOnlyList<Alias>> GetAllAliasesAsync(CancellationToken cancellationToken);
}
