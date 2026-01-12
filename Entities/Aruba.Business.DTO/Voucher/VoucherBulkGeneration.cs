
namespace Aruba.Business.DTO.Voucher
{
    public class VoucherBulkGeneration : VoucherGenerationBase
    {
        public int Quantity { get; set; }
        public string ReportEmailAddress { get; set; }
    }
}