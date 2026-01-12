using Aruba.Business.DTO.Enums;
using System;

namespace Aruba.Business.DTO
{
    public class FiberServiceInActivationFilterParameters
    {
        public string ConnectivityServiceStatusIds { get; set; }
        public string InternalStatusIds { get; set; }
        public bool? IsActivationAppointmentDateConfirmed { get; set; }
        public string AreaCode { get; set; }
        public string ProviderCode { get; set; }
        public string ActivationTypeIds { get; set; }
        public DateTime? ActivationRequestDateFrom { get; set; }
        public DateTime? ActivationRequestDateTo { get; set; }
        public DateTime? DacDateFrom { get; set; }
        public DateTime? DacDateTo { get; set; }
        public FiberServiceOrderCustomerType? OrderCustomerType { get; set; }
        public string SortBy { get; set; }
        public string SortMode { get; set; }
        public int? CurrentPage { get; set; }
        public int? PageSize { get; set; }
    }
}