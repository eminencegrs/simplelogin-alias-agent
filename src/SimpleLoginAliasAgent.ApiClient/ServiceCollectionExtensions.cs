using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Refit;

namespace SimpleLoginAliasAgent.ApiClient;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSimpleLoginApiClient(
        this IServiceCollection services,
        IConfiguration configuration,
        string apiKey)
    {
        services
            .AddOptions<SimpleLoginApiClientOptions>()
            .Bind(configuration.GetSection(SimpleLoginApiClientOptions.SectionName))
            .Validate(
                options => Uri.TryCreate(
                    options.BaseUrl,
                    UriKind.Absolute,
                    out var uri) &&
                    (uri.Scheme == Uri.UriSchemeHttps ||
                     uri.Scheme == Uri.UriSchemeHttp),
                "SimpleLogin:BaseUrl must be an absolute HTTP or HTTPS URL.")
            .Validate(
                options => options.TimeoutSeconds > 0,
                "SimpleLogin:TimeoutSeconds must be greater than zero.")
            .ValidateOnStart();

        services
            .AddRefitGeneratedClient<ISimpleLoginApiClient>(RefitSettings.ForJsonContext(SimpleLoginJsonContext.Default))
            .ConfigureHttpClient((serviceProvider, client) =>
            {
                var options = serviceProvider
                    .GetRequiredService<IOptions<SimpleLoginApiClientOptions>>()
                    .Value;

                client.BaseAddress = new Uri(options.BaseUrl);
                client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
                client.DefaultRequestHeaders.Add("Authentication", apiKey);
            });

        return services;
    }
}
