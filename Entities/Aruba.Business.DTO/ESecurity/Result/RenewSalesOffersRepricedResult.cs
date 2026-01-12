using Aruba.Business.DTO.ESecurity.Result;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class RenewSalesOffersRepricedResult : BaseResult
    {
        public List<ProductInReprice> ProductsInReprice { get; set; }
    }
}
