using System;
using System.Collections.Generic;
using System.Text;

namespace MMS.ChecksDepositProcessor.Common
{
    public static class ExponentialBackoff
    {
        public static bool ShouldRetry(this int currentRetryCount, int maxRetryCount, short deltaBackoffInMinutes, out TimeSpan retryInterval)
        {
            if (currentRetryCount <= maxRetryCount)
            {
                var val = Math.Pow(deltaBackoffInMinutes, currentRetryCount);
                retryInterval = val == 1 ? TimeSpan.Zero : TimeSpan.FromMinutes(val);
                return true;
            }

            retryInterval = TimeSpan.Zero;
            return false;
        }
    }
}
