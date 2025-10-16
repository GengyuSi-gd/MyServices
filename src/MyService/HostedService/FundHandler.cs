using Common.Interface;
using Microsoft.Extensions.Logging;
using MMS.ChecksDepositProcessor.Common.locking;
using MMS.ChecksDepositProcessor.Logic;

namespace MyService.HostedService
{
    public class FundHandler : BackgroundJobBase
    {

        #region MemberVariables

        private const string PARAM_MAX_RETRY_DAY = "MaxRetryCount";
        private const string TRANSACTION_SUFFIX = "XRDCCR";
        private readonly ILogger<FundHandler> _logger;

        #endregion

        #region Constructors    

        public FundHandler(ILogger<FundHandler> logger,  IProcessorConfiguration configuration
            , IConflictScheduleController conflictScheduleController) : base(configuration, logger, conflictScheduleController)
        {
            _logger = logger;
            _configuration = configuration;
            _handlerName = GetType().Name;
            if (_configuration.ConfigGroup.Values.Any(o => o.HandlerName == _handlerName && o.Enable))
            {
                _JobName = _configuration.ConfigGroup.Values.First(o => o.HandlerName == _handlerName && o.Enable).JobName;
            }
        }

        #endregion

        protected override async Task PerformATask(DateTime nextruntime, CancellationToken cancellationToken, IDisposable[] appLocks)
        {
            await Task.Run(() => Process(cancellationToken), cancellationToken);
            if (appLocks != null)
            {
                foreach (IDisposable appLock in appLocks)
                {
                    appLock.Dispose();
                    //_log.Debug(_handlerName, "Release lock" + DateTime.Now.ToString("HH:m:s tt.ffff"));
                    _logger.LogDebug(0, "Releasing lock at " + DateTime.Now.ToString("HH:m:s tt.ffff"), _JobName, null);
                }
            }
        }

        public void Process(CancellationToken token)
        {
            var jobConfigurations = _configuration.ConfigGroup.Values.First(o => o.HandlerName == _handlerName && o.Enable).Configuration;
            var parameters = jobConfigurations.Keys.FirstOrDefault(x => x.Key == PARAM_MAX_RETRY_DAY);

            _logger.LogInformation($"{_JobName}: Start processing at ({DateTime.Now.ToLongTimeString()})");

            int.TryParse(parameters.Value, out var maxRetryDay);

           

            _logger.LogInformation($"{_JobName}: End processing at ({DateTime.Now.ToLongTimeString()})");
        }
    }
}
