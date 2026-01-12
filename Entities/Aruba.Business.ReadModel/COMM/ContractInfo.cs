using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ContractInfo
    {
        //public int ContractCode { get; set; }
        public string CustomerCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string BusinessName { get; set; }
        public string Username { get; set; }
        public string CompanyCode { get; set; }
        public string BrandCode { get; set; }
        public string BrandName { get; set; }
        public string Description { get; set; }
        public List<string> CategoryCodes { get; set; }
        public int ContractStatusID { get; set; }
        public DateTime? ActivatedOnUtc { get; set; }
        public DateTime? ExpiresOnUtc { get; set; }
        public DateTime? DeactivatedOnUtc { get; set; }
        public string ContractCode { get; set; }
 
    }
}