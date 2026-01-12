using System.Collections.Generic;

namespace Aruba.Business.ReadModel.Voucher
{
    public class VoucherBulkGenerationResult
    {
        public VoucherBulkGenerationResult()
        {
            this.VoucherCodes = new List<string>();
        }

        public List<string> VoucherCodes { get; set; }
        public bool EmailSent { get; set; }
        public int VoucherInsertedNumber { get; set; }
    }
}
