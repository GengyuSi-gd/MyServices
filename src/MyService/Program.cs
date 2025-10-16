using ChecksDepositProcessor.extension;
using Common.Interface;
using Common.locking;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Xml;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MMS.ChecksDepositProcessor.Common.locking;
using MyService.HostedService;
using MyService.PeriodicTimerHostedService;

namespace MyService
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            var builder = Host.CreateApplicationBuilder(args);
            builder.Configuration.SetBasePath(Directory.GetCurrentDirectory());
            builder.Configuration.AddEnvironmentVariables();
            builder.Configuration.AddXmlFile("App.config", optional: true, reloadOnChange: true);
            builder.Configuration.AddXmlFile($"config.{builder.Environment.EnvironmentName}.xml", true, true);
            
            //builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            //builder.Configuration.AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true);

            builder.Services.AddLogging();

            builder.Services.AddTransient<IProcessorConfiguration, ProcessorConfiguration>();
            builder.Services.AddTransient<IConflictScheduleController, SqlDistributedLockScheduleController>();
            

            builder.Services.AddHostedService<FundHandler>();
            builder.Services.AddHostedService<CronJobService>();
            builder.Services.AddHostedService<PeriodicTimerLoggerService>();
            
            var app = builder.Build();
            app.Run();



        }

    }
}
