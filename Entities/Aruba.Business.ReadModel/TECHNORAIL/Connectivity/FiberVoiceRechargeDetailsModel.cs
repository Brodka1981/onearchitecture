using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class FiberVoiceRechargeDetailsModel
    {
        public int DetailsId { get; set; }
        public int FiberServiceId { get; set; }
        public int ItemsId { get; set; }
        public int OrderId { get; set; }
        public FiberServiceVoiceRechargeStatus Status { get; set; }
        public DateTime LastElaborationDate { get; set; }
        public decimal? Amount { get; set; }
        public string RequestId { get; set; }
        public int? WorkOrderId { get; set; }
    }
}
