namespace Aruba.Business.DTO.TECHNORAIL.ESecurity.Conventions
{
    public class UserEnabledConventionCheckRequest
    {
        public int ServiceTypeId { get; set; }
        public string ConventionCode { get; set; }
        public OwnerData OwnerData { get; set; }
    }
}
