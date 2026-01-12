using System;

namespace Aruba.Workflow.ESecurity.ExternalProviders.DocFly
{
    public class DocFlyProvisioningService
    {
        internal readonly int version;
        internal readonly string uri;
        internal readonly string username;
        internal readonly string password;
        internal readonly int timeoutInMilliseconds;
        internal readonly string userToImpersonate;
        internal readonly string clientId;
        internal readonly string provider;

        public DocFlyProvisioningService(string uri, string username, string password, int version = 2)
            : this(version, uri, username, password, 2000)
        { }

        public DocFlyProvisioningService(int version, string uri, string username, string password, string loginAs)
            : this(version, uri, username, password, 2000)
        {
            userToImpersonate = loginAs;
        }

        public DocFlyProvisioningService(int version, string uri, string username, string password, int timeoutInMilliseconds, string clientId = "", string provider = "")
        {
            if (string.IsNullOrWhiteSpace(uri)) throw new ArgumentNullException("uri");
            if (!uri.EndsWith("/")) uri += "/";
            this.version = version;
            this.uri = uri;
            this.username = username;
            this.password = password;
            this.timeoutInMilliseconds = timeoutInMilliseconds;
            this.clientId = clientId;
            this.provider = provider;
        }

        public IDocFlySession SignIn()
        {
            switch (version)
            {
                case 2:
                    return new DocFlySession(this);

                case 3:
                    return new DocFly3Session(this);

                default:
                    throw new NotImplementedException();
            }
        }
    }
}