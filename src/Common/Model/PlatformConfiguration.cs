namespace Common.Model
{
    public class PlatformConfiguration
    {
        public List<Platform> Platforms { get; set; }
    }

    public class Platform
    {
        public string PlatformId { get; set; }

        public string FundingEndPoint { get; set; }

        public string NotificationEndPoint { get; set; }

        public string FraudScoringEngineEndPoint { get; set; }

        public string CheckDepositServiceEndPoint { get; set; }
    }
}
