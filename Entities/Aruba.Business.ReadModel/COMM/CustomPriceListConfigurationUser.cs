using System;
namespace Aruba.Business.ReadModel
{
    public class CustomPriceListConfigurationUser
    {
        public int ConfigurationId { get; set; }
        public string Login { get; set; }
        public DateTime ValidityBeginUtc { get; set; }
        public DateTime? ValidityEndUtc { get; set; }

    }
}
