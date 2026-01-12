namespace Aruba.Interfaces.Office365.Models
{
    public class PartnerContract
    {
        public int      ContractType { get; set; }
        public string   Name { get; set; }
        public string   DefaultDomainName { get; set; }
        public string   ObjectId { get; set; }
        public string   PartnerContext { get; set; }
        public string   TenantId { get; set; }
    }
}