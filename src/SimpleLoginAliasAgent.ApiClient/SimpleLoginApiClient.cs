using SimpleLoginAliasAgent.ApiClient.Models;
using Refit;

namespace SimpleLoginAliasAgent.ApiClient;

public interface ISimpleLoginApiClient
{
    [Get("/api/v2/aliases")]
    Task<GetAliasesResponse> GetAliasesAsync(
        [AliasAs("page_id")] int pageId,
        CancellationToken cancellationToken = default);
}
