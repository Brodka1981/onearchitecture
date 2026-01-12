using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Business.ReadModel.Voucher
{
    public class VoucherBulkGenerationResult
    {
        public VoucherBulkGenerationResult()
        {
            this.VoucherCodes = new List<string>();
        }

        public List<string> VoucherCodes { get; set; }
    }
}
