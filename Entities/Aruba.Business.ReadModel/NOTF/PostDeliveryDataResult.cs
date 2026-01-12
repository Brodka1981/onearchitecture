using System;

namespace Aruba.Business.ReadModel
{
    public class PostDeliveryDataResult
    {
        public Guid ID { get; set; }
        public bool Success { get; set; }
        public string Recipient { get; set; }
        public string Message { get; set; }
    }

}
