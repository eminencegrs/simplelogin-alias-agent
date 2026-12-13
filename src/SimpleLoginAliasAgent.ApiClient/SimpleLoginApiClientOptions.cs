namespace SimpleLoginAliasAgent.ApiClient;

public sealed class SimpleLoginApiClientOptions
{
    public const string SectionName = "SimpleLoginAPI";

    public string BaseUrl { get; set; } = string.Empty;
    public int TimeoutSeconds { get; set; } = 30;
}
