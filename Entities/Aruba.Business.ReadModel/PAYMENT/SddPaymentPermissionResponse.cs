using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class SddPaymentPermissionResponse
    {
        public bool SddPaymentAllowed { get; set; }
        public bool ForceIbanCheck { get; set; }
        public bool ForceFiscalDataCheck { get; set; }
        public List<ForceFiscalDataCheckServiceDetail> ForceFiscalDataCheckServiceList { get; set; }
    }

    public class ForceFiscalDataCheckServiceDetail
    {
        public int ServiceId { get; set; }
        public int ProductType { get; set; }
        public int ServiceType { get; set; }
    }
}