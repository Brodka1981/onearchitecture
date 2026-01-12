namespace Aruba.Business.DTO
{
    public class RaidConfiguration
    {
        public int? HddArticleId { get; set; }
        public int Quantity { get; set; }
        public string DescArticoloHdd { get; set; }
        public RaidConfigurationType RaidType { get; set; }
    }

    public enum RaidConfigurationType
    {
        NORAID = 0,
        RAID0 = 1,
        RAID1 = 2,
        RAID5 = 3,
        CUSTOM = 99
    }
}
