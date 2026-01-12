using Aruba.Business.DTO.Enums;
using System;

namespace Aruba.Business.DTO
{
    public class FiberServiceEmptyInterventionGetPinsParameters
    {
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public DateTime? CreationDateFrom { get; set; }
        public DateTime? CreationDateTo { get; set; }
        public string Pin { get; set; }
        public int? ServiceId { get; set; }
        public string OrderCodeOlo { get; set; }
        public FiberServiceEmptyInterventionPinStatuses? Status { get; set; }
        public FiberServiceOrderCustomerType? OrderCustomerType { get; set; }
    }
}