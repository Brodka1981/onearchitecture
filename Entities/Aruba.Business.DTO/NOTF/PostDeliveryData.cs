using System;

namespace Aruba.Business.DTO
{
    public class PostDeliveryData
    {
        public Guid ID { get; set; }
        /// <summary>
        /// Channel ID: 1-Email, 2-SMS
        /// </summary>
        public int ChannelID { get; set; }
        public string Recipient { get; set; }
        public bool IsCopy { get; set; }
        public string SubjectCopyPrefix { get; set; }
        /// <summary>
        /// Sender is optional
        /// </summary>
        public string Sender { get; set; }
    }

}
