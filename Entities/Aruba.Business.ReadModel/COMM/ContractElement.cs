using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ContractElement
    {
        public bool IsRoot { get; set; }
        public string Description { get; set; }
        public int ContractElementStatusID { get; set; }
        public string ProductCode { get; set; }
        public string ProductName  { get; set; }
        public int Quantity { get; set; }
        public DateTime? ActivatedOnUtc { get; set; }
        public DateTime? ExpiresOnUtc { get; set; }
        public DateTime? DeactivatedOnUtc { get; set; }
        public List<ServiceInfo> Services { get; set; }
    }
}