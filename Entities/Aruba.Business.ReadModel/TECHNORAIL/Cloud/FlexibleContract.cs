using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class FlexibleContract
    {
        public int FlexibleContractID { get; set; }
        public int IDCloudComputing { get; set; }
        public int? InvoiceFrequency { get; set; }
        public string Note { get; set; }
        public string OperatorName { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public DateTime? DeletedOnUtc { get; set; }
        public DateTime? ModifiedOnUtc { get; set; }
        public int StatusID { get; set; }
        public int ActivationStatusID { get; set; }
        public string InitialParameters { get; set; }
        public bool? HasActivationError { get; set; }
        public string LastMessage { get; set; }
        public decimal? MonthlyCommitment { get; set; }
        public decimal? MonthlyProjection { get; set; }
        public DateTime? MonthlyProjectionUpdatedOnUtc { get; set; }
        public string ContractCode { get; set; }
        public string OfferCode { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public int? MonthsDuration { get; set; }
        public bool? EnableCommitmentAdjustmentOrder { get; set; }
        public bool HideContractInCustomerArea { get; set; }
    }
}
