namespace Aruba.Business.DTO
{
    public class SpidOrder : ESecurityServiceOrderBase
    {
        public int? SpidIdentityId { get; set; }
        public string IdentityRecognitionSelectedCode { get; set; }
        public ShipmentDetail ShipmentDetail { get; set; }

        public bool? IsAutoRenew { get; set; }
        public bool IsIdentityRenew { get; set; }
    } 
}
