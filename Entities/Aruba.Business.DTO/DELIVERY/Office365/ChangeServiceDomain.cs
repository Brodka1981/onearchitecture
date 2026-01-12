namespace Aruba.Business.DTO
{
    public class ChangeServiceDomain
    {
        public int ServiceId { get; set; }
        public ReadModel.Enums.Office365DomainTypes Variant { get; set; }
        public string AdminName { get; set; }
        public int? DomainId { get; set; }
        public string DomainName { get; set; }
        public string SubDomainName { get; set; }

    }
}