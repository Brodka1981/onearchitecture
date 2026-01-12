using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class MyDatacenterCloudBackupOrderInternal : MyDatacenterModuleOrderInternal
    {
        public MyDatacenterCloudBackupOrderInternal()
        {
        }

        public MyDatacenterCloudBackupOrderInternal(MyDatacenterModuleOrder order, List<LegalContractSignature> contractSignatures, 
                                                    int? loginID, int? customerCode, string companyCode, string brandCode,
                                                    int? paymentID, FirstOrderPriceList firstOrderPriceList = null, string voucherCode = "")
                    : base(order, contractSignatures, loginID, customerCode, companyCode, brandCode, paymentID, firstOrderPriceList, voucherCode)
        {
        }
    }
}
