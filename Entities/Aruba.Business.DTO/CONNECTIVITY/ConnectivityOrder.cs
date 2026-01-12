using Aruba.Business.DTO.Enums;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class ConnectivityOrder
    {
        public ConnectivityType ConnectivityType { get; set; }
        public FiberServiceConnectionType ConnectionType { get; set; }
        public FiberServiceProvider Provider { get; set; }
        public FiberServiceTechnology Technology { get; set; }
        public string PriceListCode { get; set; }
        public string ProductCode { get; set; }
        public string RouterProductCode { get; set; }
        public string SupportProductCode { get; set; }
        public string ActivationMainProductCode { get; set; }
        public string ActivationExtraProductCode { get; set; }
        public List<string> AdditionalServiceProductCodes { get; set; }
        public List<string> OneTimeExtraCostProductCodes { get; set; }
        public List<string> RecurringExtraCostProductCodes { get; set; }
        public int? ServiceId { get; set; }
        public int Duration { get; set; }
        public int CustomerId { get; set; }
        public int LoginId { get; set; }
        public ConnectivityContactData ContactData { get; set; }
        public ConnectivityActivationInfo ActivationInfo { get; set; }
        public SelectedPaymentType SelectedPayment { get; set; }
        public CustomerInvoiceIdentity CustomerInvoiceIdentity { get; set; }
        public List<LegalContractSignature> ContractSignatures { get; set; }
        public int? RenewJobId { get; set; }
        public string VoucherCode { get; set; }
        public bool IsInternal { get; set; }
        public bool IsServiceReactivationAttempt { get; set; }
        public FiberYoloHomeAssistanceOrder YoloHomeAssistance { get; set; }
        public FiberYoloCyberSecurityOrder YoloCyberSecurity { get; set; }
        public string PurchaseSessionId { get; set; }
        public string IdentityDocumentSelfVerificationId { get; set; }
        public FiberServiceOrderSource? OrderSource { get; set; }
    }
}