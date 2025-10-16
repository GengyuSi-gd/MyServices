namespace Common.Model
{
    public class PartnerConfiguration
    {
        public List<Partner> Partners { get; set; }
    }

    public class Partner
    {
        public string PlatformId { get; set; }

        public string PartnerId { get; set; }
    }

    public class ChecksDepositProcessor
    {
        public CdpPartnerConfiguration PartnerConfiguration { get; set; }
    }
    public class CdpPartnerConfiguration
    {
        public Partner Partner { get; set; }
    } 

    public class ChecksDepositConfigurationRoot
    {
        public object CheckDeposit { get; set; }
        public ChecksDepositProcessor ChecksDepositProcessor { get; set; }
    }
}
