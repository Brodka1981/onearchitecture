using Newtonsoft.Json;
using System.Collections.Generic;

namespace Aruba.Interfaces.DeliveryProvider.PushProvider.HMS
{
    /// <summary>
    /// Represents request parameter for topic management.
    /// </summary>
    public sealed class TopicManagementRequest
    {
        /// <summary>
        /// Gets or sets the specified topic.
        /// </summary>
        [JsonProperty("topic")]
        public string Topic { get; set; }

        /// <summary>
        /// Gets or sets the specified tokens.
        /// </summary>
        [JsonProperty("tokenArray")]
        public List<string> Tokens { get; set; }
    }
}
