using Newtonsoft.Json;

namespace Aruba.Interfaces.DeliveryProvider.PushProvider.HMS
{
    /// <summary>
    /// Represents the response messages sent by the AGC backend service when sending a single
    /// message. Primarily consists of the message ID (Name) that indicates success handoff to AGC.
    /// </summary>
    public class SingleMessageResponse
    {
        private const string SendMessageSuccessCode = "80000000";
        /// <summary>
        /// Gets or sets the result code.
        /// </summary>
        [JsonProperty("code")]
        public string Code { get; set; }

        /// <summary>
        /// Gets or set the result message.
        /// </summary>
        [JsonProperty("msg")]
        public string Message { get; set; }

        /// <summary>
        /// Gets or set a request ID corresponding to the request.
        /// </summary>
        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        /// <summary>
        /// Gets or set the raw response returned by the HMS service.
        /// </summary>
        [JsonIgnore]
        public string RawResponse { get; set; }

        public bool SendMessageSucceed()
        {
            return Code.Equals(SendMessageSuccessCode, System.StringComparison.OrdinalIgnoreCase);
        }
    }
}
