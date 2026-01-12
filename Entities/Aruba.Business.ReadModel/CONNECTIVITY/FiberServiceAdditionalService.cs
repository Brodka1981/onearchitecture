using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceAdditionalService
    {
		public int AdditionalServiceId { get; set; }
		public int FiberServiceId { get; set; }
		public FiberServiceAdditionalServiceType AdditionalServiceType { get; set; }
		public ServiceStatuses ServiceStatus { get; set; }
		public DateTime? ActivatedOnUtc { get; set; }
		public DateTime? DeactivatedOnUtc { get; set; }
		public DateTime? DeactivationScheduledOnUtc { get; set; }
		public int? PendingWorkOrderId { get; set; }
		public DateTime? FirstBilledOnUtc { get; set; }
		public DateTime? LastBilledOnUtc { get; set; }
		public DateTime? AlwaysBillFromDate { get; set; }
		public DateTime? AlwaysBillToDate { get; set; }
		public int? BillingAdjustmentOrderItemId { get; set; }
		public string ProductCode { get; set; }
		public bool IsExtraBandwidth { get; set; }
		public string PriceListCode { get; set; }
		public int? LinkedAdditionalServiceId { get; set; }
	}
}