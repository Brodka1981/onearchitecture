using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceRevertedSddOrderResult
    {
        public int? CurrentPage { get; set; }
        public int TotalRecord { get; set; }
        public List<FiberServiceRevertedSddOrder> Orders { get; set; }
    }

    public class FiberServiceRevertedSddOrder
    {
        public int OrderId { get; set; }
        public int ServiceId { get; set; }
        public string OFResourceId { get; set; }
        public DateTime? ActivationDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public bool IsAutoSuspensionEnabled { get; set; }
        public string Login { get; set; }
        public string Customer { get; set; }
        public decimal TotalWithVat { get; set; }
        public ConnectivityServiceStatus ConnectivityStatus { get; set; }
        public bool IsProcessed { get; set; }
        public DateTime SuspensionDate { get; set; }
        public DateTime DeactivationDate { get; set; }
    }
}