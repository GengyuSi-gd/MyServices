using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using Common.Interface;
using Common.Model;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace ChecksDepositProcessor.extension
{
    [ExcludeFromCodeCoverage(Justification = "Contains configuration code, not business logic, making its coverage metrics non-essential")]
    public class ProcessorConfiguration : IProcessorConfiguration
    {
        private readonly ILogger<ProcessorConfiguration> _logger;
        private readonly bool isLinux = RuntimeInformation.IsOSPlatform(OSPlatform.Linux);
        private  IConfiguration _configuration;

        public ProcessorConfiguration(ILogger<ProcessorConfiguration> logManager, IConfiguration config)
        {
            _logger = logManager;
            _configuration = config;

            try
            {
                if (config == null)
                    return;
                ConnectionString = config.GetConnectionString("DefaultConnection");
                HttpTimeOut =Convert.ToInt32(config.GetSection("AppSettings:HttpTimeOut").Value);
                MaxRetryHours = Convert.ToInt32(config.GetSection("AppSettings:MaxRetryHours").Value);
                NextRetryInterval = Convert.ToInt32(config.GetSection("AppSettings:NextRetryInterval").Value);
                CmdTimeOut = config.GetSection("AppSettings:CmdTimeOut").Value;
                SmtpHostName = (config.GetSection("AppSettings:SmtpHostName").Value);
                FromEmailNotification = (config.GetSection("AppSettings:FromEmailNotification").Value);
                ToEmailsNotification = config.GetSection("AppSettings:ToEmailsNotification").Value;
                MaxTableParameterRowCount = Convert.ToInt32(config.GetSection("AppSettings:MaxTableParameterRowCount").Value);
                CheckDepositBaseAddress = config.GetSection("AppSettings:CheckDepositBaseAddress").Value;
                LegacyCheckDepositBaseAddress = config.GetSection("AppSettings:LegacyCheckDepositBaseAddress").Value;
                CheckDepositCutoffTime= config.GetSection("AppSettings:CheckDepositCutoffTime").Value;

                ProviderName = config.GetSection("connectionStrings:ProviderName").Value;
                Name = config.GetSection("connectionStrings:Name").Value;

                var jobsSection = config.GetSection("Jobs");
                var jobSection = jobsSection.GetSection("Job");

                if (jobSection == null) return;
                ConfigGroup = new Dictionary<string, Job>();

                var pChildren = jobSection.GetChildren();
                foreach (var pChild in pChildren)
                {
                    var jobConfiguration = pChild.GetSection("Configuration");
                    var keys = jobConfiguration.GetSection("Key");
                    if (keys == null) continue;
                    var key = keys.GetChildren().ToDictionary(
                        keyValue => keyValue.Key,
                        keyValue =>
                        {
                            return keyValue.Value;
                        });
                    var pConfig = pChild.Get<Job>();
                    pConfig.Configuration.Keys = key;
                    ConfigGroup.Add(pChild.Key, pConfig);
                }


                #region "Platform and Partner Configuration"
                var platformsSection = config.GetSection("PlatformConfiguration");
                var platformSection = platformsSection.GetSection("Platform");

                if (platformSection == null) return;
                PlatformConfigGroup = new Dictionary<string, Platform>();
                var platformSectionChildren = platformSection.GetChildren();
                foreach (var pChild in platformSectionChildren)
                {
                    var pConfig = pChild.Get<Platform>();
                    PlatformConfigGroup.Add(pChild.Key, pConfig);
                }
                #endregion

            }
            catch (Exception e)
            {
                _logger.LogError(e, $"[ProcessorConfiguration]: Failed to read Configuration file config.xml. Error: {e.Message}. StackTrace: {e.StackTrace}");
            }
        }

        public int MaxTableParameterRowCount { get; set; }
        public Dictionary<string, Job> ConfigGroup { get; set; }

        public string ConnectionString { get; set; }
        public string CmdTimeOut { get; set; }

        public string SmtpHostName { get; set; }

        public string FromEmailNotification { get; set; }

        public string ToEmailsNotification { get; set; }    

        public int HttpTimeOut { get; set; }
        public int MaxRetryHours { get; set; }
        public int NextRetryInterval { get; set; }  
        public string CheckDepositBaseAddress { get; set; }

        public string LegacyCheckDepositBaseAddress { get; set; }

        public string CheckDepositCutoffTime { get; set; }
        public string ProviderName { get; set; }
        public string Name { get; set; }    
           
        public Dictionary<string, Platform> PlatformConfigGroup { get; set; }

        public Dictionary<string, Partner> PartnerConfigGroup
        {
            get
            {
                return GetPartnerConfigGroup(_configuration);
            }
            set
            {
                // No need to set the value as it is always fetched from the configuration
            }
        }

        private static bool IsNetworkPath(string value)
        {
            return value.StartsWith("\\\\");
        }

        
       
        private Dictionary<string, Partner> GetPartnerConfigGroup(IConfiguration config)
        {
           var partnerConfigGroup = new Dictionary<string, Partner>();
            try
            {
                var partnersSection = config.GetSection("PartnerConfiguration");
                var partnerSection = partnersSection.GetSection("Partner");
                if (partnerSection == null) return partnerConfigGroup;
                var partnerSectionChildren = partnerSection.GetChildren();
                foreach (var pChild in partnerSectionChildren)
                {
                    var pConfig = pChild.Get<Partner>();
                    partnerConfigGroup.Add(pChild.Key, pConfig);
                }
                _logger.LogInformation($"Get PartnerConfigGroup from DB at {DateTime.Now}.", "MRDCFeatureConfig");
            }
            catch (Exception e)
            {
                _logger.LogError(e, $"[ProcessorConfiguration]: Failed to read Configuration from DB. Error: {e.Message}. StackTrace: {e.StackTrace}");

            }
            return partnerConfigGroup;

        }
    }

  
}
