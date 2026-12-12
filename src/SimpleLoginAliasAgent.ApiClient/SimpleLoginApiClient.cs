using Microsoft.Extensions.Logging;
using SimpleLoginAliasAgent.Application.Aliases;

namespace SimpleLoginAliasAgent.ApiClient;

public class SimpleLoginApiClient(ILogger<SimpleLoginApiClient> logger) : ISimpleLoginApiClient
{
    public async Task<IReadOnlyList<Alias>> GetAliasesAsync(CancellationToken cancellationToken)
    {
        logger.LogDebug("Fetching aliases from SimpleLogin API...");

        return await Task.FromResult(Enumerable.Empty<Alias>().ToList());
    }
}
