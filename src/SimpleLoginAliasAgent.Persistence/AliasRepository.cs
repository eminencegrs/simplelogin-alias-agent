using Microsoft.Extensions.Logging;
using SimpleLoginAliasAgent.Application.Aliases;

namespace SimpleLoginAliasAgent.Persistence;

public class AliasRepository(ILogger<AliasRepository> logger) : IAliasRepository
{
    public Task ReplaceAllAsync(
        IReadOnlyList<Alias> aliases,
        CancellationToken cancellationToken)
    {
        logger.LogDebug("Saving aliases to the database...");

        return Task.CompletedTask;
    }
}
