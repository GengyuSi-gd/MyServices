using Common.Interface;
using Microsoft.Extensions.Logging;
using MMS.ChecksDepositProcessor.Common.locking;

namespace Common.locking
{
    public class SqlDistributedLockScheduleController: IConflictScheduleController
    {
        private readonly ILogger<SqlDistributedLockScheduleController> _logger;
        private string _handlerName;
        private readonly IProcessorConfiguration _configuration;
       // private JobConfigurationSettingModel _configurationObj { get; } 
        public SqlDistributedLockScheduleController(ILogger<SqlDistributedLockScheduleController> logger, IProcessorConfiguration configuration)
        {
            _configuration = configuration;
            _logger = logger;
            _handlerName = string.Empty;
        }

        public void SetHandlerName(string handlerName)
        {
            _handlerName = handlerName;
        }

        public bool HasNoConflictJob(string lockName, CancellationToken token, out IDisposable[] applocks,string handlerName = null)
        {
            handlerName = handlerName ?? _handlerName;
            _logger.LogInformation(@"11122,sqllock name {handlerName}");

            _logger.LogDebug("sqllock name {handlerName}, Getting lock at " + DateTime.Now.ToString("HH:m:s tt.ffff"));
            if (string.IsNullOrWhiteSpace(lockName))
                throw new Exception("Cannot find the lock name, please add it in configure file or do not use SqlDistributedLockHandler");

            List<string> lockNames = lockName.Split(',').ToList();
            lockNames.Sort();
            IDistributedLock[] sqlDistributedLocks = CreateSqlDistributedLocks(lockNames);

            List<IDisposable> appLockList = new List<IDisposable>(lockNames.Count);
            foreach (IDistributedLock sqlDistributedLock in sqlDistributedLocks)
            {
                IDisposable theLock = sqlDistributedLock.TryAcquire(TimeSpan.FromSeconds(30), token);

                // waiting for next run if the app lock is not got (conflicted by other jobs)
                if (theLock == null)
                {
                    _logger.LogWarning( $"handlerName {handlerName}, Cannot start the job because the conflict job running, waiting the next run. Lock name is: {sqlDistributedLock.LockName}");
                    applocks = appLockList.ToArray();
                    return false;
                }

                // if service is cancelled
                if (token.IsCancellationRequested)
                {
                    applocks = appLockList.ToArray();
                    return false;
                }

                appLockList.Add(theLock);
            }

            applocks = appLockList.ToArray();
            return true;
        }

        public virtual IDistributedLock[] CreateSqlDistributedLocks(List<string> lockNames)
        {
            IDistributedLock[] sqlDistributedLocks = new IDistributedLock[lockNames.Count];
            for (int i = 0; i < lockNames.Count; i++)
            {
                sqlDistributedLocks[i] = new SqlDistributedLock(lockNames[i],_configuration.ConnectionString);
            }
            return sqlDistributedLocks;
        }
    }
}