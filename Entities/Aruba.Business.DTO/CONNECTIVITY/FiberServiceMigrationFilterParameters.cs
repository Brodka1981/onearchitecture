using Aruba.Business.DTO.Enums;
using System;

namespace Aruba.Business.DTO
{
    public class FiberServiceMigrationFilterParameters
    {
        public FiberServiceMigrationType MigrationType { get; set; }
        public int? OrderId { get; set; }
        public string ResourceId { get; set; }
        public FiberServiceWorkOrderStatus? Status { get; set; }
        public string RequestOrderCode { get; set; }
        public DateTime? RequestedOnUtcFrom { get; set; }
        public DateTime? RequestedOnUtcTo { get; set; }
        public ConnectivityServiceStatus? ConnectivityServiceStatus { get; set; }
        public ServiceStatus? InternalServiceStatus { get; set; }
        public FiberServiceOrderCustomerType? OrderCustomerType { get; set; }
        public bool? ExcludeCompleted { get; set; }
        public string SortBy { get; set; }
        public string SortMode { get; set; }
        public int? CurrentPage { get; set; }
        public int? PageSize { get; set; }
    }
}