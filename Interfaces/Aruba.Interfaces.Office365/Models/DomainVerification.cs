namespace Aruba.Interfaces.Office365.Models
{
    internal class DomainVerification
    {
        public string   CanonicalName { get; set; }
        public bool?    IsOptional { get; set; }
        public string   ObjectId { get; set; }
        public int?     Ttl { get; set; }
        public string   Label { get; set; }
    }

    internal class Domain
    {
        public string Name { get; set; }
        public int Status { get; set; }
    }
}
