using Common.Model;

namespace Common.Interface
{

   public interface IProcessorConfiguration
    {
        string ConnectionString { get; set; }
        string CmdTimeOut { get; set; }
        int HttpTimeOut { get; set; }
        string CheckDepositBaseAddress { get; set; }
        string LegacyCheckDepositBaseAddress { get; set; }
        string CheckDepositCutoffTime { get; set; }
        string ProviderName { get; set; }
        string Name { get; set; }   
        int MaxTableParameterRowCount { get; set; }
        Dictionary<string, Job> ConfigGroup { get; set; }

        Dictionary<string, Platform> PlatformConfigGroup { get; set; }

        Dictionary<string, Partner> PartnerConfigGroup { get; set; }

        int MaxRetryHours { get; set; }

        int NextRetryInterval { get; set; }

        string SmtpHostName { get; set; }   

        string FromEmailNotification { get; set; }

        string ToEmailsNotification { get; set; }
    }
}
