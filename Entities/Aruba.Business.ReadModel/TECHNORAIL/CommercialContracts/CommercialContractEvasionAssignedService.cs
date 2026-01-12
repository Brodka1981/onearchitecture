using System;
namespace Aruba.Business.ReadModel
{
    public class CommercialContractEvasionAssignedService
    {
        public int CommContractsServicesID { get; set; }
        public int CommContractsServiceTypeID { get; set; }
        public int CommContractsServiceArticleID { get; set; }
        public int ServiceId { get; set; }
        public string Name { get; set; }
        public DateTime? ExpirationDate { get; set; }
    }
}