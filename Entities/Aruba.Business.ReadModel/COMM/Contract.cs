using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class Contract : ContractInfo
    {
        public Contract() { }

        public Contract(ContractInfo source)
        {
            //ContractID = source.ContractID;
            ContractCode = source.ContractCode;
            CustomerCode = source.CustomerCode;
            FirstName = source.FirstName;
            LastName = source.LastName;
            BusinessName = source.BusinessName;
            Username = source.Username;
            CompanyCode = source.CompanyCode;
            BrandCode = source.BrandCode;
            BrandName = source.BrandName;
            Description = source.Description;
            CategoryCodes = new List<string>(source.CategoryCodes);
            ContractStatusID = source.ContractStatusID;
            ActivatedOnUtc = source.ActivatedOnUtc;
            ExpiresOnUtc = source.ExpiresOnUtc;
            DeactivatedOnUtc = source.DeactivatedOnUtc;
        }

        public List<ContractElement> ContractElements { get; set; }
        public List<OrderInfo> Orders { get; set; }
    }
}