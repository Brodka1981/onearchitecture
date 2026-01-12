using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Aruba.Interfaces.DeliveryProvider.PushProvider.HMS
{
    /// <summary>
    /// This is the entry point to all server-side AGConnect Cloud Messaging (HCM) operations. You
    /// can get an instance of this class via <c>AGConnectMessaging.DefaultInstance</c>.
    /// </summary>
    public sealed class AGConnectMessaging : IDisposable
    {

        public AGConnectMessaging(AGConnectApp app)
        {
            MessagingClient = new AGConnectMessagingClient(app.Options);
        }

        private AGConnectMessagingClient MessagingClient { get; set; }

        /// <summary>
        /// Sends a message to the HCM service for delivery. The message gets validated both by
        /// the Admin SDK, and the remote HCM service. A successful return value indicates
        /// that the message has been successfully sent to HCM, where it has been accepted by the
        /// AGC service.
        /// </summary>
        /// <returns>A task that completes with a message ID string, which represents
        /// successful handoff to HCM.</returns>
        /// <exception cref="ArgumentNullException">If the payload argument is null.</exception>
        /// <exception cref="AGConnectException">If an error occurs while sending the
        /// message.</exception>
        /// <param name="jsonContent">The message to be sent. Must not be null and in json format.</param>
        public async Task<SingleMessageResponse> SendAsync(string jsonContent)
        {
            return await MessagingClient.SendAsync(jsonContent).ConfigureAwait(false);
        }

        /// <summary>
        /// Subscribes a list of registration tokens to a topic.
        /// </summary>
        /// <param name="registrationTokens">A list of registration tokens to subscribe.</param>
        /// <param name="topic">The topic name to subscribe to.</param>
        /// <returns>A task that completes with a <see cref="TopicManagementResponse"/>, giving details about the topic subscription operations.</returns>
        public async Task<TopicManagementResponse> SubscribeToTopicAsync(IEnumerable<string> registrationTokens, string topic)
        {
            return await MessagingClient.SubscribeToTopicAsync(registrationTokens, topic).ConfigureAwait(false);
        }

        /// <summary>
        /// Unsubscribes a list of registration tokens from a topic.
        /// </summary>
        /// <param name="registrationTokens">A list of registration tokens to unsubscribe.</param>
        /// <param name="topic">The topic name to unsubscribe from.</param>
        /// <returns>A task that completes with a <see cref="TopicManagementResponse"/>, giving details about the topic unsubscription operations.</returns>
        public async Task<TopicManagementResponse> UnsubscribeFromTopicAsync(IEnumerable<string> registrationTokens, string topic)
        {
            return await MessagingClient.UnsubscribeFromTopicAsync(registrationTokens, topic).ConfigureAwait(false);
        }


        #region IDisposable Support

        private bool disposedValue;
        private void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    if (MessagingClient != null)
                    {
                        MessagingClient.Dispose();
                        MessagingClient = null;
                    }
                }
                disposedValue = true;
            }
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        #endregion

    }
}
