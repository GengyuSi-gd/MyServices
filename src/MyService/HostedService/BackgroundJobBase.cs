
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Common;
using Common.Interface;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MMS.ChecksDepositProcessor.Common.locking;
using NCrontab;

namespace MMS.ChecksDepositProcessor.Logic
{
    public abstract class BackgroundJobBase : IHostedService, IDisposable
    {
        private Task _executingTask;
        private readonly CancellationTokenSource _stoppingCts = new CancellationTokenSource();
        private IConflictScheduleController _conflictScheduleController;
        protected IProcessorConfiguration _configuration;
        protected ILogger<BackgroundJobBase> _logger;
       // protected JobConfigurationSettingModel ConfigurationObj { get; }
        protected bool Stopping { get; private set; }
        protected string _handlerName;
        protected string _JobName;
        private bool _firstTime;

        protected BackgroundJobBase(IProcessorConfiguration configuration, ILogger<BackgroundJobBase> logManager, IConflictScheduleController conflictScheduleController)
        {
            _handlerName = GetType().Name;
            // ConfigurationObj = configuration.Get<JobConfigurationSettingModel>();
            _configuration = configuration;
            _logger = logManager;
            _firstTime = true;
            _conflictScheduleController = conflictScheduleController;
            _conflictScheduleController.SetHandlerName(_handlerName);
            if (_configuration.ConfigGroup.Values.Any(o => o.HandlerName == _handlerName && o.Enable))
            {
                _JobName = _configuration.ConfigGroup.Values.First(o => o.HandlerName == _handlerName && o.Enable).JobName;
            }
        }

        protected abstract Task PerformATask(DateTime nextruntime, CancellationToken cancellationToken, IDisposable[] appLocks);
        protected async Task BackgroundTask(CancellationToken cancellationToken)
        {
            var configurationObj = _configuration.ConfigGroup;
           var schedule = configurationObj.Values.FirstOrDefault(o => o.HandlerName == _handlerName && o.Enable);
            if (schedule == null || schedule.Enable == false)
            {
                return; 
            }
            _logger.LogInformation(@"{_JobName}, {schedule.BusinessDayCronSchedule}");
            if (schedule.BusinessDayCronSchedule.Length > 0)
                while (!Stopping)
                {
                    _conflictScheduleController.SetHandlerName(_handlerName);
                    await ScheduleAndWaitTrigger(DateTime.UtcNow, cancellationToken, schedule.SqlLockOn);
                }
            else
                _logger.LogInformation(@"{_JobName}, No scheduler at the moment");
        }

        public virtual Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("starting " + _JobName);
            _executingTask = BackgroundTask(_stoppingCts.Token);

            // If the task is completed then return it, this will bubble cancellation and failure to the caller
            if (_executingTask.IsCompleted)
            {
                return _executingTask;
            }

            // Otherwise it's running
            return Task.CompletedTask;
        }

        public virtual async Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("stopping " + _JobName);
            Stopping = true;
            // Stop called without start
            if (_executingTask == null)
            {
                return;
            }

            try
            {
                // Signal cancellation to the executing method
                _stoppingCts.Cancel();
            }
            finally
            {
                // Wait until the task completes or the stop token triggers
                await Task.WhenAny(_executingTask, Task.Delay(Timeout.Infinite, cancellationToken));
            }
        }

        public virtual void Dispose()
        {
            _logger.LogInformation("disposing " + _JobName);
            _stoppingCts.Cancel();
        }

        private async Task<DateTime> ScheduleAndWaitTrigger(DateTime nextRunDateUtcTime, CancellationToken cancellationToken, bool sqlLockOn)
        {
            // var schedule = ConfigurationObj.Jobs.First(o => o.Name == _handlerName && o.Enable);
            var configurationObj = _configuration.ConfigGroup;
            var schedule = configurationObj.Values.FirstOrDefault(x=>x.HandlerName == _handlerName && x.Enable);

            var cronTabSchedule = BankHolidaysHelper.IsAHoliday(nextRunDateUtcTime) ? 
                schedule?.HolidayCronSchedule : schedule?.BusinessDayCronSchedule;


            try
            {
                DateTime runDateUtcTime; 
                if (schedule.EnforceStartNow && _firstTime)
                {
                    _firstTime = false;
                    runDateUtcTime = nextRunDateUtcTime;
                }
                else
                {
                    //parse the cron schedule
                    var expression = cronTabSchedule.Trim();
                    var options = new CrontabSchedule.ParseOptions
                    {
                        IncludingSeconds = expression.Split(' ').Length > 5
                    };
                    var s = CrontabSchedule.Parse(expression, options);
                    var nextOccurenceTime = s.GetNextOccurrence(nextRunDateUtcTime.ToLocalTime());
                    runDateUtcTime = nextOccurenceTime.ToUniversalTime();
                }

                await WaitingForScheduleTriggers(runDateUtcTime, cancellationToken);

                //check to see if there is conflict job in db
                // process handler
                IDisposable[] appLocks = null;
                try
                {
                    //await PerformATask(runDateUtcTime, cancellationToken);
                    if (sqlLockOn)
                    {
                        if (_conflictScheduleController == null ||
                            _conflictScheduleController.HasNoConflictJob(_JobName, cancellationToken,
                                out appLocks, _handlerName)) //todo pass handlerName
                        {
                            //no need to change the schedule time 
                            await PerformATask(runDateUtcTime, cancellationToken, appLocks);
                        }
                        else
                        {
                            //there is a lock, so the runDateUtcTime will be min so it will not fire
                            runDateUtcTime = DateTime.MinValue;
                        }
                    }
                    else
                    {
                        await PerformATask(runDateUtcTime, cancellationToken, null);
                    }

                }
                catch (Exception e)
                {
                    _logger.LogError(e, _JobName+ ", Unhandled exception is caught, please ask admin to handle it.");
                }


                return runDateUtcTime;
            }
            catch (Exception e)
            {
                _logger.LogError(e, _JobName+ ": Invalid Cron Expression in configuration");
                throw new Exception("Invalid Cron Expression in configuration");
            }
        }

        private async Task WaitingForScheduleTriggers(DateTime nextRunDateUtcTime, CancellationToken token)
        {
            _logger.LogInformation($"{_JobName}, The job will be started at {nextRunDateUtcTime.ToLocalTime()}");

            var now = DateTime.UtcNow;
            if (nextRunDateUtcTime < now || nextRunDateUtcTime == now)
                return;
            var timeSpan = nextRunDateUtcTime - now;
            try
            {
                await Task.Delay(timeSpan, token);
            }
            catch (TaskCanceledException e)
            {
                //// ignored
                _logger.LogError(e, @"{_JobName}, The job is cancelled manually.");
            }

        }


    }
}
