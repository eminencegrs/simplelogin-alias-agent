using SimpleLoginAliasAgent.ApiClient;
using SimpleLoginAliasAgent.Application.Aliases;
using SimpleLoginAliasAgent.Persistence;
using SimpleLoginAliasAgent.Worker;
using SimpleLoginAliasAgent.Worker.Configuration;

var builder = Host.CreateApplicationBuilder(args);

builder.Services
    .AddOptions<RefreshOptions>()
    .Bind(builder.Configuration.GetSection("Refresh"))
    .Validate(o => o.Interval > TimeSpan.Zero, "Refresh interval must be positive.")
    .ValidateOnStart();

builder.Services.AddHostedService<Worker>();

builder.Services.AddSingleton<RefreshAliasesService>();
builder.Services.AddSingleton<ISimpleLoginApiClient, SimpleLoginApiClient>();
builder.Services.AddSingleton<IAliasRepository, AliasRepository>();

await builder.Build().RunAsync();
