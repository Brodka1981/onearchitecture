using System;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceTechnorailRevertedSddOrder
	{
		public int ServiceId { get; set; }
		public int OrderId { get; set; }
		public int CustomerId { get; set; }
		public DateTime RejectedDate { get; set; }
	}
}