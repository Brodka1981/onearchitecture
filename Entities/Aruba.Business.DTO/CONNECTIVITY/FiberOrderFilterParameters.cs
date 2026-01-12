using Aruba.Business.DTO.Enums;
using System;

namespace Aruba.Business.DTO
{
    public class FiberOrderFilterParameters
    {
        public int? OrderId { get; set; }
        public string OFResourceId { get; set; }
        public string OFServiceId { get; set; }
        public string Login { get; set; }
        public string ContactLastName { get; set; }
        public string OrderCodeOlo { get; set; }
        public string ConnectivityStatusIds { get; set; }
        public string InternalStatusIds { get; set; }
        public string ActivationTypeIds { get; set; }
        public FiberServiceOrderType? OrderType { get; set; }
        public FiberServiceOrderCustomerType? OrderCustomerType { get; set; }
        public DateTime? OrderDateFrom { get; set; }
        public DateTime? OrderDateTo { get; set; }
        public DateTime? ActivationDateFrom { get; set; }
        public DateTime? ActivationDateTo{ get; set; }
        public DateTime? ActivationRequestDateFrom { get; set; }
        public DateTime? ActivationRequestDateTo { get; set; }
        public DateTime? DACDateFrom { get; set; }
        public DateTime? DACDateTo { get; set; }
        public bool? IPV4Static { get; set; }
        public bool? IsPaid { get; set; }
        public string Pop { get; set; }
        public string Svlan { get; set; }
        public string PaymentTypeIds { get; set; }
        public bool? HasVoiceService { get; set; }
        public int? VoiceStatus { get; set; }
        public string VoiceClientId { get; set; }
        public string VoiceNumberPortability { get; set; }
        public string VoicePhoneNumber { get; set; }
        public string ProviderCode { get; set; }
        public string ConnectionTypeCode { get; set; }
        public int? CustomerDocumentId { get; set; }
        public string SortBy { get; set; }
        public string SortMode { get; set; }
        public int? CurrentPage { get; set; }
        public int? PageSize { get; set; }
        public ActivationProblemType? ActivationProblemTypeId { get; set; }
    }
}