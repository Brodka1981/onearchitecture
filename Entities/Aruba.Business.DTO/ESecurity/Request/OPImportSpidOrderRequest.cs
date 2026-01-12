using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class OPImportSpidOrderRequest
    {
        public ReadModel.CustomerResult CustomerData { get; set; }
        public IdentityService IdentityService { get; set; }
        public List<SpidOTPServices> OptServices { get; set; }
        public List<SpidL3Services> L3Services { get; set; }
        public List<ContractConsensus> Contracts { get; set; }
        public bool SendMailOrderConfirm { get; set; }
        public bool UseCustomTemplateForNotifications { get; set; }
        public string ConventionCode { get; set; }
        public string RequestClientIp { get; set; }
    }
}
