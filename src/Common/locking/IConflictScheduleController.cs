using System;
using System.Threading;

namespace MMS.ChecksDepositProcessor.Common.locking
{
    public interface IConflictScheduleController
    {
        bool HasNoConflictJob(string lockName, CancellationToken token, out IDisposable[] applocks, string handlerName = null);
        void SetHandlerName(string handlerName);
    }
}