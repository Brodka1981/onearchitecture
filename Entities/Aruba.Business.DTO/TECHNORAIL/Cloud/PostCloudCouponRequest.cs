using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class PostCloudCouponRequest
    {
        /// <summary>
        /// false checks only, true checks creates and sends
        /// </summary>
        public bool GenerateAndSend { get; set; }

        /// <summary>
        /// ValidForRenewing  or not
        /// </summary>
        public bool ValidForRenewing { get; set; }

        /// <summary>
        /// List of coupon requests to manage
        /// </summary>
        public List<PostCloudCouponRequestItem> CouponRequestItems { get; set; }
    }
}