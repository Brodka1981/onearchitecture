
using Newtonsoft.Json;

namespace Aruba.Interfaces.DeliveryProvider.PushProvider.HMS
{
    /// <summary>
    /// Represents response result for topic management.
    /// </summary>
    public sealed class TopicManagementResponse : SingleMessageResponse
    {
        /// <summary>
        /// Gets or sets the count of failure.
        /// </summary>
        [JsonProperty("failureCount")]
        public int FailureCount { get; set; }

        /// <summary>
        /// Gets or sets the count of success.
        /// </summary>
        [JsonProperty("successCount")]
        public int SuccessCount { get; set; }
    }
}
