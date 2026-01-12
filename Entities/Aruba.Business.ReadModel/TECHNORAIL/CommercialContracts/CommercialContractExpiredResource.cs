using System;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractExpiredResource
    {
        public int ContractId { get; set; }
        public string ContractCode { get; set; }
        public string CompanyName { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string Commune { get; set; }
        public string Login { get; set; }
        public string PartitaIva { get; set; }
        public DateTime? ContractExpirationDate { get; set; }
        public int? ContractContentTypeID { get; set; }
        public string CloudLogin { get; set; }
    }
}