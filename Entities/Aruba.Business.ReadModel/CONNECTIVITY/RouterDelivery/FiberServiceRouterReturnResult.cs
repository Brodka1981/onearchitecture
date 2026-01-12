using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceRouterReturnResult
    {
        public int? CurrentPage { get; set; }
        public int TotalRecord { get; set; }
        public List<FiberServiceRouterReturn> RouterReturns { get; set; }
    }

    public class FiberServiceRouterReturn
    {
        public int RouterReturnId { get; set; }
        public int ServiceId { get; set; }
        public string OFResourceId { get; set; }
        public int WorkOrderId { get; set; }
        public DateTime ProcessingStartedOnUtc { get; set; }
        public int? RouterReturnOrderId { get; set; }
        public FiberServiceWorkOrderStatus RouterReturnStatus { get; set; }
        public string PickupCode { get; set; }
        public DateTime? PickupScheduledOnUtc { get; set; }
        public DateTime? ReturnedOnUtc { get; set; }
        public bool IsCustomerUnreachable { get; set; }
        public int? OrderId { get; set; }
        public FiberServiceOrderCustomerType? OrderCustomerType { get; set; }
        public int ChangeNumber { get; set; }
    }
}