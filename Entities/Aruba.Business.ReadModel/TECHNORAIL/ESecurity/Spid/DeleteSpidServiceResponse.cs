using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class DeleteSpidServiceResponse
    {
        public DeleteSpidServiceResult ServiceReport { get; set; }
        public DeleteExentricaServiceResult ExentricaServiceReport { get; set; }
        public List<int> OrdersToDelete { get; set; }
        public ChangeSPIDIdentificationTypeResponse IdentificationTypeResponse { get; set; }
        public List<CustAreaOrderResponse> DeleteOrderReport { get; set; }
    }
}
