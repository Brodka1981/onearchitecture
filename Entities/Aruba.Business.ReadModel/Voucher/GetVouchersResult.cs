using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Business.ReadModel.Voucher
{

    public class GetVouchersResult 
    {
        public int Count { get; set; }
        public List<VoucherResult> Vouchers { get; set; }
    }

    public class VoucherResult
    {
        public int ID { get; set; }
        public string Code { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedOnUtc { get; set; }
        public string ModifiedBy { get; set; }
    }
}
