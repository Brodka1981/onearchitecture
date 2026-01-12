using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class RaidConfigurationBase
    {
        public int Quantity { get; set; }
        public string ProductCode { get; set; }
        public RaidConfigurationType RaidType { get; set; }
    }

    public class RaidConfiguration : RaidConfigurationBase
    {
        public int? HddArticleId { get; set; }
        public string DescArticoloHdd { get; set; }
    }
}
