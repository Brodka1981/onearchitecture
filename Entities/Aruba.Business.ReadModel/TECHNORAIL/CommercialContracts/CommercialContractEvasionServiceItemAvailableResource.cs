using System;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractEvasionServiceItemAvailableResource
    {
        public string Code { get; set; }

        public string Description { get; set; }

        public DateTime? CreationDate { get; set; }
        public bool IsCreationPending { get; set; }
    }
}
