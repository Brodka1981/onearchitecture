using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class PostCloudCouponRequestItemWfParam : PostCloudCouponRequestItem
    {
        /// <summary>
        /// check result code
        /// </summary>
        public string ResultCode { get; set; }
        public string NotificationResult { get; set; }
                
    }
}