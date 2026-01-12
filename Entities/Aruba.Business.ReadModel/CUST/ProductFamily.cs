using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ProductFamilyInfo
    {
        public string ProductFamilyCode { get; set; }
        public string Name { get; set; }
        public int ContractElementCount { get; set; }
        public List<ProductFamilyInfo> ProductFamilyDetails{ get; set; }
    }

    public class ProductFamily : ProductFamilyInfo
    {
        public int ContractsCount { get; set; }
        public bool ForcedShow { get; set; }
    }
}
