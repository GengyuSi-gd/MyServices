using Cronos;
using Microsoft.Extensions.Hosting;

public class CronJobService : BackgroundService
{
    private readonly CronExpression _expression = CronExpression.Parse("0/1 * * * *"); // every 1 minute
    private DateTimeOffset _nextRun = DateTimeOffset.MinValue;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var now = DateTimeOffset.Now;
            if (now >= _nextRun)
            {
                // Do work
                Console.WriteLine("CronJobService running");

                _nextRun = _expression.GetNextOccurrence(now.DateTime.ToUniversalTime()) ?? DateTimeOffset.MaxValue;
            }
            await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
        }
    }
}