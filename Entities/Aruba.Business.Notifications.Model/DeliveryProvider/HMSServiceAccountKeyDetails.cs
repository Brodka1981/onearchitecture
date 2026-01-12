using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Aruba.Business.Notifications.Model.DeliveryProvider
{
    public class HMSServiceAccountKeyDetails
    {
        /// <summary>
        /// Gets or sets the login url that use to request access token, it's optional.
        /// </summary>
        public string LoginUri { get; set; }

        /// <summary>
        /// Gets or sets the API base path, it's optional.
        /// This property is optional.
        /// </summary>
        public string ApiBaseUri { get; set; }

        /// <summary>
        /// Gets or sets the APP ID from AGC.
        /// </summary>
        public string ClientId { get; set; }

        /// <summary>
        /// Gets orset the App Secret from AGC.
        /// </summary>
        public string ClientSecret { get; set; }

        public Uri GetSendMessageUri()
        {
            return GetActionUri("messages:send");
        }

        public Uri GetSubscribeTopicUri()
        {
            return GetActionUri("topic:subscribe");
        }

        public Uri GetUnsubscribeTopicUri()
        {
            return GetActionUri("topic:unsubscribe");
        }

        private Uri GetActionUri(string action)
        {
            return new Uri($"{ApiBaseUri}/{ClientId}/{action}");
        }

    }
}
