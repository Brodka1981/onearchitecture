using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractServiceItemInfo
    {
        public int ServiceItemId { get; set; }
        public CommercialContractServiceStatus? Status { get; set; }
    }
}
