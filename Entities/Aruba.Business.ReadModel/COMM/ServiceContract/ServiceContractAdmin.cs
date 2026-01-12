using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class ServiceContractAdmin
    {
        public string CompanyCode { get; set; } 
        public string CompanyName { get; set; } 
        public string BrandCode { get; set; } 
        public string BrandName { get; set; } 
        public string ContractCode { get; set; } 
        public int ContractStatusID { get; set; } 
        public bool? IsProcessing { get; set; } 
        public string MainCategoryCode { get; set; } 
        public string Description { get; set; } 
        public DateTime? ActivatedOnUtc { get; set; } 
        public DateTime? ExpiresOnUtc { get; set; } 
        public string CustomerCode { get; set; } 
        public string Username { get; set; } 
        public string FirstName { get; set; } 
        public string LastName { get; set; }
        public string BusinessName { get; set; } 
    }
}
