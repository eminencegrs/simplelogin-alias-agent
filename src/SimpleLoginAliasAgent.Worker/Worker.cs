using Microsoft.Extensions.Options;
using SimpleLoginAliasAgent.Application.Aliases;
using SimpleLoginAliasAgent.Worker.Configuration;

namespace SimpleLoginAliasAgent.Worker;

public sealed class Worker(
    RefreshAliasesService refreshService,
    IOptions<RefreshOptions> options,
    ILogger<Worker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(options.Value.Interval);

        do
        {
            try
            {
                await refreshService.RefreshAsync(stoppingToken);
                logger.LogInformation("Alias refresh completed.");
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                logger.LogInformation("Alias refresh canceled.");
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Alias refresh failed.");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
