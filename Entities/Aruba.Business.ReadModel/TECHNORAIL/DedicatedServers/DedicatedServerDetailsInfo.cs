using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class DedicatedServerDetailsInfo : ServerBaseInfo
    {
        public List<ServerDetailsInfoElement> Attributes { get; set; }
        public string ProductCode { get; set; }
        public string ProductDescription { get; set; }
        public bool IsAutomaticallyRenewed { get; set; }
        public bool IsManaged { get; set; }
        public bool IsWebMatrix { get; set; }
        public bool Renewable { get; set; }
        public bool CanBeBought { get; set; }
        public Dictionary<string, string> OfferDetails { get; set; }
        public Dictionary<string, string> UpgradeDetails { get; set; }
        public BandwidthItem BandwidthFlat { get; set; }
        public BandwidthConsumption BandwidthConsumption { get; set; }
        public string SwitchIp { get; set; }
        public int? SwitchPort { get; set; }
        public int? CloudBackupArticleId { get; set; }
        public int? CloudBackupAccountId { get; set; }
        public string CloudBackupUsername { get; set; }
        public bool HasPleskLicense { get; set; }
        public bool IsPleskLicenseActive { get; set; }
        public bool HasUnEvadedItems { get; set; }
        public List<DedicatedServerAutoMigrateProduct> AutoMigrateProducts { get; set; }
        public List<RaidConfigurationBase> RaidConfigurations { get; set; }

        public bool IsIn100MbRack { get; set; }

        public int? HddSoInstallArticleId { get; set; }
        public string HddSoInstallArticleDesc { get; set; }

        public bool IsVDSOpenStack => VDSOpenStackDetailsInfo != null; 
        public VDSOpenStackServerResult VDSOpenStackDetailsInfo { get; set; }

        public List<MyDatacenterProjectLite> IncludedInDataCenters { get; set; } = new List<MyDatacenterProjectLite>();
        public CustomPriceListInfo CustomPriceListInfo { get; set; }

    }
}