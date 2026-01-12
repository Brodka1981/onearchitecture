using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceComplianceCommunicationDetails
    {
        public int FiberServiceComplianceCommunicationDetailId { get; set; }
        public int FiberServiceComplianceCommunicationId { get; set; }
        public FiberServiceComplianceCommunicationDetailStatuses FiberServiceComplianceCommunicationDetailStatusId { get; set; }
        public DateTime? SendAtUtc { get; set; }
        public string SendErrorMessage { get; set; }
        public FiberServiceComplianceCommunicationServiceTypes FiberServiceComplianceCommunicationServiceTypeId { get; set; }
        public int ServiceId { get; set; }
        public string LineIdentificationCode { get; set; }
        public string Login { get; set; }
        public string CustomerSurname { get; set; }
        public string CustomerName { get; set; }
        public string Email { get; set; }
        public string Service { get; set; }
        public bool? HasVoice { get; set; }
        public DateTime? ContractRenewDate { get; set; }
        public int? OrderId { get; set; }
        public decimal? PeriodFeePriceList { get; set; }
        public decimal? PeriodFeePromotion { get; set; }
        public decimal? ActivationCost { get; set; }
        public decimal? VatRate { get; set; }
        public int? PaymentPeriod { get; set; }
    }
}
