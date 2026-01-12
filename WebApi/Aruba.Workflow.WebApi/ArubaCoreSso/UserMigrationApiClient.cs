using Aruba.Interfaces.Helpers.KeyCloak;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace Aruba.Workflow.WebApi.ArubaCoreSso
{
    public class UserMigrationApiClient
    {
        private static readonly string MigrationApiUrl = ConfigurationManager.AppSettings["ArubaCoreSso.UserMigration.MigrationApi.ApiUrl"];
        private static readonly string KeycloakApiUrl = ConfigurationManager.AppSettings["ArubaCoreSso.UserMigration.Keycloak.ApiUrl"];
        private static readonly string KeycloakClientId = ConfigurationManager.AppSettings["ArubaCoreSso.UserMigration.Keycloak.ClientId"];
        private static readonly string KeycloakClientSecret = ConfigurationManager.AppSettings["ArubaCoreSso.UserMigration.Keycloak.ClientSecret"];
        private static readonly string KeycloakScope = ConfigurationManager.AppSettings["ArubaCoreSso.UserMigration.Keycloak.Scope"];

        private static string accessToken;
        private static readonly object tokenOperationLock = new object();

        public UserMigrationApiResult MigrateUser(string login, CancellationToken cancellationToken) => ExecuteApiOperation(client =>
            {
                var request = new HttpRequestMessage(HttpMethod.Post, $"{MigrationApiUrl}/{HttpUtility.UrlEncode(login)}");

                using (request)
                {
                    HttpResponseMessage response = SendRequest(() => client.SendAsync(request, cancellationToken), endpointDescription: request.RequestUri.ToString());
                    using (response)
                    {
                        return UserMigrationApiResult.FromHttpResponse(response);
                    }
                }
            }, cancellationToken);

        private UserMigrationApiResult ExecuteApiOperation(Func<HttpClient, UserMigrationApiResult> operation, CancellationToken cancellationToken)
        {
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = CreateAuthHeader(GetToken(cancellationToken, forceRefreshToken: false));
                UserMigrationApiResult result = operation(client);

                if (result.ResponseStatus == HttpStatusCode.Unauthorized)
                {
                    client.DefaultRequestHeaders.Authorization = CreateAuthHeader(GetToken(cancellationToken, forceRefreshToken: true));
                    result = operation(client);
                }

                return result;
            }
        }

        private static HttpResponseMessage SendRequest(Func<Task<HttpResponseMessage>> sendingDelegate, string endpointDescription)
        {
            if (!ServicePointManager.SecurityProtocol.HasFlag(SecurityProtocolType.Tls12))
            {
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            }

            try
            {
                return sendingDelegate().GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesSSO.ERR_SSO_MIGRATIONAPI_REQUESTFAILURE.AddPar(endpointDescription ?? "(unknown)"), ex);
            }
        }

        private static AuthenticationHeaderValue CreateAuthHeader(string token) => new AuthenticationHeaderValue("Bearer", token);

        private string GetToken(CancellationToken cancellationToken, bool forceRefreshToken)
        {
            lock (tokenOperationLock)
            {
                if (accessToken == null || forceRefreshToken)
                {
                    try
                    {
                        var keykloakInterface = new KeyCloakInterface(KeycloakApiUrl, KeycloakClientId, KeycloakClientSecret, KeycloakScope);
                        accessToken = keykloakInterface.GetAccessToken(cancellationToken);
                    }
                    catch (Exception ex)
                    {
                        throw new WorkflowOperationException(MessageCodesSSO.ERR_SSO_MIGRATIONAPI_AUTHREQUESTFAILURE, ex);
                    }
                }
            }
            return accessToken;
        }
    }
}