namespace Aruba.Business.DTO
{
    public class SubConservationOrder : ESecurityServiceOrderBase
    {
        public int Duration { get; set; }
        public bool? IsAutoRenew { get; set; }
    }
}
