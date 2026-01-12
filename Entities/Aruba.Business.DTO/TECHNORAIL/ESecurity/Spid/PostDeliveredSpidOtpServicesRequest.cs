using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class PostDeliveredSpidOtpServicesRequest
    {
        public List<PostDeliveredSpidOtpService> Services { get; set; }
    }

    public class PostDeliveredSpidOtpService
    {
        public int ServiceID { get; set; }
        public int DurationInMonth { get; set; }
    }
}
