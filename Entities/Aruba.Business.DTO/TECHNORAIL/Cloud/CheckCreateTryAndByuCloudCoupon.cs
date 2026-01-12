using System;

namespace Aruba.Business.DTO
{
    public class CheckCreateTryAndBuyCloudCoupon
    {
        /// <summary>
        /// Request Ondex
        /// </summary>
        public int RequestIndex { get; set; }
        /// <summary>
        /// Send to
        /// </summary>
        public string SendTo { get; set; }
        /// <summary>
        /// TaxId
        /// </summary>
        public string TaxId { get; set; }
        /// <summary>
        /// Result code
        /// </summary>
        public string ResultCode { get; set; }
        /// <summary>
        /// Result code
        /// </summary>
        public DateTime RequestDate { get; set; }
    }
}
