using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
{
    public class MultiOrderInfo
    {
        public string MultiOrderID { get; set; }        

        public int? Version { get; set; }
        
        public DateTime? OrderDate { get; set; }

        public decimal? TotalPrice { get; set; }

        public MultiOrderStatus Status { get; set; }

        public MultiOrderServiceStatus ServiceStatus { get; set; }

        public string CurrencyCode { get; set; }
        public bool IsAnticipated { get; set; }
    }
}
