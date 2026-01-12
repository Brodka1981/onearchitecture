using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class PostNotificationEventResult
    {
        public IEnumerable<PostDeliveryDataResult> DeliveryData { get; set; }
    }
}
