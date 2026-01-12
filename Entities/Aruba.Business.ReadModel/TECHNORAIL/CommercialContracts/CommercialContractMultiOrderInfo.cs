using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractMultiOrderInfo
    {
        public string MultiOrderID { get; set; }
        public int ContractVersionId { get; set; }
        public DateTime Date { get; set; }
        public decimal TotalCost { get; set; }
        public string RequestSavingType { get; set; }
        public CommContractsRequestSavingType? RequestSavingTypeId { get; set; }
        public bool Canceled { get; set; }
        public bool IsCancellable { get; set; }
        public bool IsFullyEvaded { get; set; }
        public List<CommercialContractOrderInfo> Orders { get; set; }
        public DateTime? MaxCommunicationDataOnUtc { get; set; }
    }
}