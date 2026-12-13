using SimpleLoginAliasAgent.ApiClient;
using SimpleLoginAliasAgent.Application.Aliases;
using SimpleLoginAliasAgent.Persistence;
using SimpleLoginAliasAgent.Worker;
using SimpleLoginAliasAgent.Worker.Configuration;

var builder = Host.CreateApplicationBuilder(args);

var apiKey = await MacKeychainApiKeyProvider.GetApiKeyAsync();

builder.Services
    .AddOptions<RefreshOptions>()
    .Bind(builder.Configuration.GetSection("Refresh"))
    .Validate(o => o.Interval > TimeSpan.Zero, "Refresh interval must be positive.")
    .ValidateOnStart();

builder.Services.AddHostedService<Worker>();

builder.Services.AddSingleton<RefreshAliasesService>();
builder.Services.AddSingleton<IAliasesService, AliasesService>();
builder.Services.AddSingleton<IAliasRepository, AliasRepository>();
builder.Services.AddSimpleLoginApiClient(builder.Configuration, apiKey);

await builder.Build().RunAsync();
