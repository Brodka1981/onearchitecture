using Aruba.Business.Notifications.Model.DeliveryProvider;
using System;

namespace Aruba.Interfaces.DeliveryProvider.PushProvider.HMS
{
    /// <summary>
    /// This is the entry point to the AGConnect Admin SDK. It holds configuration and state common
    /// to all APIs exposed from the SDK.
    /// <para>Use one of the provided <c>Create()</c> methods to obtain a new instance.</para>
    /// </summary>
    public sealed class AGConnectApp : IDisposable
    {

        public AGConnectApp(HMSServiceAccountKeyDetails options) 
        {
            Options = options;
            Messaging = new AGConnectMessaging(this);
        }

        public HMSServiceAccountKeyDetails Options { get; }
        public AGConnectMessaging Messaging { get; private set; }

        #region IDisposable Support

        private bool disposedValue;
        private void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    if (Messaging != null)
                    {
                        Messaging.Dispose();
                        Messaging = null;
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
