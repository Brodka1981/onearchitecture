namespace Aruba.Business.ReadModel
{
    public class CatalogRuleInfo
    {
        public string CategoryACode { get; set; }
        public string ProductACode { get; set; }
        public int? MinQuantity { get; set; }
        public int? Maxquantity { get; set; }
        public int RuleTypeID { get; set; } //(Root, Addon, Incompatible, Upgrade, Downgrade, Applicability, Notification, Custom)
        public string CategoryBCode { get; set; }
        public string ProductBCode { get; set; }
        public string ApplicabilityVerifier { get; set; }
        public bool Locked { get; set; }
    }
}