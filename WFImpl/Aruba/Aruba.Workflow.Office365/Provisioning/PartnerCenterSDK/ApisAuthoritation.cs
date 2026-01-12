using System;
using Microsoft.IdentityModel.Clients.ActiveDirectory;
using PartnerCenterSDK;

namespace Aruba.Workflow.Office365.Provisioning.PartnerCenterSDK
{
    public interface PartnercenterApisAuthorization
    {
        AuthenticationResult GetPartnercenterAuth();
    }

    public interface GraphApisAuthorization
    {
        AuthenticationResult GetGraphAuth();
    }

    internal class ApisAuthoritationService : PartnercenterApisAuthorization, GraphApisAuthorization
    {
        private readonly ProvisioningConfig cfg;
        private readonly AuthenticationContext authContext;

        public ApisAuthoritationService(ProvisioningConfig cfg)
        {
            this.cfg = cfg;
            this.authContext = new AuthenticationContext(cfg.AzureADAuthory.AbsoluteUri);
        }

        public AuthenticationResult GetGraphAuth()
        {
            return GetAzureActiveDirectoryAuth(cfg.GraphResourceEndpoint, cfg.ClientAppCredential);
        }
        public AuthenticationResult GetPartnercenterAuth()
        {
            return GetAzureActiveDirectoryAuth(cfg.PartnercenterResourceEndpoint, cfg.ClientAppCredential);
        }

        private AuthenticationResult GetAzureActiveDirectoryAuth(Uri resource, ClientCredential clientCredential)
        {
            return authContext.AcquireTokenByRefreshToken(cfg.ResourcesRefreshToken, clientCredential, resource.ToRootHttpUriString());
        }
    }
}
