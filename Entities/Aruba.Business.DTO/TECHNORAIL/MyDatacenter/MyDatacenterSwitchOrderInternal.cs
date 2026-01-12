using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class MyDatacenterSwitchOrderInternal : MyDatacenterModuleOrderInternal
    {
        public MyDatacenterSwitchOrderInternal()
        {
        }

        public MyDatacenterSwitchOrderInternal(MyDatacenterModuleOrder order, List<LegalContractSignature> contractSignatures, 
                                                int? loginID, int? customerCode, string companyCode, string brandCode, int? paymentID,
                                                FirstOrderPriceList firstOrderPriceList = null, string voucherCode = "")
                    : base(order, contractSignatures, loginID, customerCode, companyCode, brandCode, paymentID, firstOrderPriceList, voucherCode)
        {
        }

        public bool IsSwitchAsAService { get; set; } = false;

    }
}
