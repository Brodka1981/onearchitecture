using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class OPImportSpidUpdateDataRequest
    {
        public string OrderID { get; set; }
        public int CustomerID { get; set; }
		public string ConventionCode { get; set; }
        public IdentityService IdentityService { get; set; }
        public List<SpidOTPServices> OptServices { get; set; }
        public List<SpidL3Services> L3Services { get; set; }

    }
}
