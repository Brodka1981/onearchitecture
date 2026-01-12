using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class ServiceContractElementAdmin
    {
        public int ContractElementID { get; set; } 
        public bool? IsRoot { get; set; } 
        public string ProductCode { get; set; } 
        public int? Quantity { get; set; } 
        public int? Periods { get; set; } 
        public int? PeriodTypeID { get; set; } 
        public string Description { get; set; } 
        public int? ContractElementStatusID { get; set; } 
        public bool? IsProcessing { get; set; }
        public bool? IsManuallyProvisioned { get; set; } 
        public DateTime? ActivatedOnUtc { get; set; }
        public DateTime? ExpiresOnUtc { get; set; }         
    }
}
