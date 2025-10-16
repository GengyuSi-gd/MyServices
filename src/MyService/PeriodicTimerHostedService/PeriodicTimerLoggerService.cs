using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace MyService.PeriodicTimerHostedService;

public class PeriodicTimerLoggerService : BackgroundService
{
    private readonly ILogger<PeriodicTimerLoggerService> _logger;
    private readonly TimeSpan _interval = TimeSpan.FromSeconds(10);

    public PeriodicTimerLoggerService(ILogger<PeriodicTimerLoggerService> logger)
    {
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(5));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            Console.WriteLine("TimedLoggerService running");
        }
    }
}