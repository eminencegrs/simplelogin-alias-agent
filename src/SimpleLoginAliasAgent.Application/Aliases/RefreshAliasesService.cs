namespace SimpleLoginAliasAgent.Application.Aliases;

public sealed class RefreshAliasesService(
    IAliasesService aliasService,
    IAliasRepository repository)
{
    public async Task RefreshAsync(
        CancellationToken cancellationToken = default)
    {
        var aliases = await aliasService.GetAllAliasesAsync(cancellationToken);
        await repository.ReplaceAllAsync(aliases, cancellationToken);
    }
}
