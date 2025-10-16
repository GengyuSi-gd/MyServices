namespace Common.Model
{
    public class ConnectionStrings
    {
        public string Name { get; set; }
        public string DefaultConnection { get; set; }
        public string ProviderName { get; set; }
    }

    public class LogLevel
    {
        public string Default { get; set; }
    }


    public class Logging
    {
        public LogLevel LogLevel { get; set; }
    }

    public class Job
    {
        public Job()
        {
            Configuration=new Configuration();
        }

        public string HandlerName { get; set; }
        public string JobName { get; set; }
        public bool Enable { get; set; }
        public string BusinessDayCronSchedule { get; set; }
        public string HolidayCronSchedule { get; set; }
        public bool EnforceStartNow { get; set; }

        public bool SqlLockOn { get; set; }
        public Configuration Configuration { get; set; }   
    }

    public class Configuration  
    {
        public Configuration()
        {
            Keys=new Dictionary<string, string>();
        }
        public Dictionary<string,string> Keys { get; set; }
    }

    public class JobConfigurationSettingModel
    {
        public ConnectionStrings ConnectionStrings { get; set; }
        public Logging Logging { get; set; }
        public string AllowedHosts { get; set; }
        public int HostAddress { get; set; }
        public List<Job> Jobs { get; set; }
    }
}
