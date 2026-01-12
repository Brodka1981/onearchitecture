using System;

namespace Aruba.Business.ReadModel.DELIVERY.ESecurity
{
    public class GetExpiringSubConservationImportResult
    {
        public int IdDocFly { get; set; }
        public string UserName { get; set; }
        public DateTime? ExpireDate { get; set; }
        public string Email { get; set; }
        public int? ServiceId { get; set; }
        public int? CustomerId { get; set; }
        public int? CompanyId { get; set; }
        public int? LoginId { get; set; }
    }
}