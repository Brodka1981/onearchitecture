namespace Aruba.Business.ReadModel
{
    public class PostCloudCouponResponse
    {
        /// <summary>
        /// an index to link request and response
        /// just to avoid returning the whole object back
        /// </summary>
        public int RequestIndex { get; set; }
        /// <summary>
        /// A code mapped to operation result
        /// </summary>
        public string ResultCode { get; set; }
        /// <summary>
        /// the generated voucher code
        /// </summary>
        public string VoucherCode { get; set; }
    }
}