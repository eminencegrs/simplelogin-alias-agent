namespace SimpleLoginAliasAgent.Application.Aliases;

public interface ISimpleLoginApiClient
{
    Task<IReadOnlyList<Alias>> GetAliasesAsync(CancellationToken cancellationToken);
}
