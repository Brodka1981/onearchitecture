using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class FiberOrderBasicInfoResult
    {
        public int? CurrentPage { get; set; }
        public int TotalRecord { get; set; }
        public List<FiberOrderBasicInfo> Orders { get; set; }
    }

    public class FiberOrderBasicInfo
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public int ServiceId { get; set; }
        public bool Canceled { get; set; }
        public bool Paid { get; set; }
        public int? PaymentType { get; set; }
        public bool Active { get; set; }
        public FiberServiceOrderType OrderType { get; set; }
        public string DescrAnagrafica { get; set; }
        public SubjectLegalType CustomerType { get; set; }
    }
}