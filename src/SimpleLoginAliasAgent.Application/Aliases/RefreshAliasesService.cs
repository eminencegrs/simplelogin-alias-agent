namespace SimpleLoginAliasAgent.Application.Aliases;

public sealed class RefreshAliasesService(
    ISimpleLoginApiClient client,
    IAliasRepository repository)
{
    public async Task RefreshAsync(CancellationToken cancellationToken)
    {
        var aliases = await client.GetAliasesAsync(cancellationToken);
        await repository.ReplaceAllAsync(aliases, cancellationToken);
    }
}
