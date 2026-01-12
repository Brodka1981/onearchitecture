using System.Collections.Generic;

namespace Aruba.Business.Notifications.Model.DeliveryProvider
{
    public class HMSProviderConfig : PushProviderConfigBase
    {
        private const string LoginUriFieldName = "loginUri";
        private const string ApiBaseUriFieldName = "apiBaseUri";
        private const string ClientIdFieldName = "clientId";
        private const string ClientSecretFieldName = "clientSecret";
        protected override string[] RequiredFields => new[]
        {
            LoginUriFieldName, ApiBaseUriFieldName , ClientIdFieldName, ClientSecretFieldName
        };

        protected override bool ValidateCustomFields()
        {
            return true;
        }

        public HMSServiceAccountKeyDetails GetCustomDetails()
        {
            Dictionary<string, string> dict = GetServiceAccountKeyAsDictionary();

            HMSServiceAccountKeyDetails resp = new HMSServiceAccountKeyDetails();

            resp.LoginUri = dict[LoginUriFieldName];
            resp.ApiBaseUri = dict[ApiBaseUriFieldName];
            resp.ClientId = dict[ClientIdFieldName];
            resp.ClientSecret = dict[ClientSecretFieldName];

            return resp;
        }
    }
}