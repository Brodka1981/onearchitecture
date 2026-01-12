using Aruba.Business.DTO.ESecurity.Result;

namespace Aruba.Business.DTO
{
    public class OPImportSpidOrderResponse : BaseResult
    {
        public string OrderID { get; set; }

        public string ServiceIdentityID { get; set; }

        public bool OnImportRetrying { get; set; }

        public bool IsImportOrderRenew { get; set; }
    }
}
