using System;
namespace Aruba.Business.ReadModel
{
    public class CustomPriceListInfo
    {
        public int PriceListId { get; set; }
        public string PriceListCode { get; set; }
        public string Name { get; set; }
        public string ProductCategoryCode { get; set; }
        public DateTime ValidityBeginUtc { get; set; }

        public int ConfigurationId { get; set; }
        public string ConfigurationDescription { get; set; }
        public string ConfigurationCode { get; set; }
        public DateTime ConfigurationValidityBeginUtc { get; set; }
        public DateTime? ConfigurationValidityEndUtc { get; set; }


        //behaviour rules
        public DateTime? ConfigurationValidityFirstPurchaseEndUtc { get; set; }
        public DateTime? ConfigurationValidityRenewEndUtc { get; set; }
        public DateTime? ConfigurationValidityUpgradeEndUtc { get; set; }
        public DateTime? ConfigurationMaxExpireUtc { get; set; }
        public string ConfigurationAllowedDurationPeriods { get; set; }
        public bool ConfigurationDisableAutoRenew { get; set; }

        public bool IsConfigurationExpired
        {
            get
            {
                return (ConfigurationValidityEndUtc.HasValue && ConfigurationValidityEndUtc.Value.Date <= DateTime.UtcNow.Date);
            }
        }
    }
}
