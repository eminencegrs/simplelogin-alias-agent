namespace SimpleLoginAliasAgent.Application.Aliases;

public interface IAliasRepository
{
    Task ReplaceAllAsync(
        IReadOnlyList<Alias> aliases,
        CancellationToken cancellationToken);
}
